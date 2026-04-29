using System.Threading.Tasks;
using OnlineShoppingAPI.Core.Dtos;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Payment gateway service interface
    /// </summary>
    public interface IPaymentGatewayService
    {
        Task<PaymentInitiateDto> InitiatePaymentAsync(int orderId, decimal amount);
        Task<PaymentVerificationDto> VerifyPaymentAsync(PaymentCallbackDto callbackDto);
        Task<bool> RefundPaymentAsync(int orderId, decimal amount);
    }
}
