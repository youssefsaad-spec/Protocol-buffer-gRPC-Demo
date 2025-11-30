using Grpc.Core;
using PaymentService.protos;

namespace PaymentService.Services
{
    public class PaymentService : protos.PaymentService.PaymentServiceBase
    {
        public override async  Task<PaymentResponse> ProcessPayment(PaymentRequest request, ServerCallContext context)
        {
            var response = new PaymentResponse
            {
                Status = PaymentStatus.Success,
            };
            Console.WriteLine($"Processing payment for UserId: {request.UserId}, Amount: {request.TotalPrice}");
            return response;
        }

    }
}
