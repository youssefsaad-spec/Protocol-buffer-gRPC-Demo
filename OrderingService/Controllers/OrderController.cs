using InventoryService.protos;
using Microsoft.AspNetCore.Mvc;
using PaymentService.protos;

namespace OrderingService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private PaymentService.protos.PaymentService.PaymentServiceClient _paymentClient;
        private InventoryService.protos.InventoryService.InventoryServiceClient _inventoryClient;
        private readonly ILogger<OrderController> logger;

        private PaymentService.protos.PaymentService.PaymentServiceClient gRPCClient
        {
            get
            {
                lock (this)
                {
                    if (_paymentClient == null)
                    {
                        var channel = Grpc.Net.Client.GrpcChannel.ForAddress("https://localhost:7013");
                        _paymentClient = new PaymentService.protos.PaymentService.PaymentServiceClient(channel);
                    }
                }
                return _paymentClient;
            }
        }

        private InventoryService.protos.InventoryService.InventoryServiceClient gRPCInventoryClient
        {
            get
            {
                lock (this)
                {
                    if (_inventoryClient == null)
                    {
                        var channel = Grpc.Net.Client.GrpcChannel.ForAddress("https://localhost:7175");
                        _inventoryClient = new InventoryService.protos.InventoryService.InventoryServiceClient(channel);
                    }
                }
                return _inventoryClient;
            }
        }
        public OrderController(ILogger<OrderController> logger)
        {
            _paymentClient = gRPCClient;
            _inventoryClient = gRPCInventoryClient;
            this.logger = logger;
        }


        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderDto orderDto)
        {

            // send two gRPC requests in parallel
            var paymentTask = Task.Run(async () =>
            {
                await _paymentClient.ProcessPaymentAsync(new PaymentRequest
                {
                    UserId = orderDto.UserId,
                    TotalPrice = (double)orderDto.Items.Sum(i => i.Price * i.Quantity)
                });
                Console.WriteLine($"Payment processed for OrderId: {orderDto.Id}");
            });

            var inventoryTask = Task.Run(async () =>
            {
                var stream = _inventoryClient.DeductItemBalance();
                foreach (var item in orderDto.Items)
                {
                    await stream.RequestStream.WriteAsync(new StockRequest
                    {
                        ItemId = item.Id,
                        Quantity = item.Quantity
                    });
                    Console.WriteLine($"Sent stock deduction for ItemId: {item.Id}, Quantity: {item.Quantity}");
                    await Task.Delay(2000);
                }
                await stream.RequestStream.CompleteAsync();
            });

            await Task.WhenAll(paymentTask, inventoryTask);
            return Ok();
        }
    }

    public class OrderDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public List<ItemDto> Items { get; set; }
    }

    public class ItemDto
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
