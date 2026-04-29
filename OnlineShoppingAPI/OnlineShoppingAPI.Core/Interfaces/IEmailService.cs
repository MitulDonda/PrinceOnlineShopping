using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Email service interface
    /// </summary>
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string htmlMessage);
        Task SendEmailAsync(List<string> to, string subject, string htmlMessage);
        Task SendOrderConfirmationAsync(string email, int orderId);
        Task SendEmailConfirmationAsync(string email, string userId, string token);
        Task SendPasswordResetAsync(string email, string resetLink);
    }
}
