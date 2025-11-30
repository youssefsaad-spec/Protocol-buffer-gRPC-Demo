using Grpc.Core;
using InventoryService.protos;

namespace InventoryService.Services
{
    public class InventoryService : protos.InventoryService.InventoryServiceBase
    {
        public override Task<StockResponse> DeductItemBalance(IAsyncStreamReader<StockRequest> requestStream, ServerCallContext context)
        {

            int totalDeducted = 0;
            // will finish when client finsihes sending messages [stream.RequestStream.CompleteAsync();]
            return Task.Run(async () =>
            {
                await foreach (var stockRequest in requestStream.ReadAllAsync())
                {
                    Console.WriteLine($"Received request to deduct {stockRequest.Quantity} from ItemId: {stockRequest.ItemId}");
                    totalDeducted += stockRequest.Quantity;
                }
                Console.WriteLine("Client finished sending stock deduction requests.");
                return new StockResponse { TotalDeducted = totalDeducted };
            });
        }

    }
}
