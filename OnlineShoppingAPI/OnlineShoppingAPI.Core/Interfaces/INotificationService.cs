using System.Threading.Tasks;
using OnlineShoppingAPI.Core.Dtos;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Notification service interface for various notification types
    /// </summary>
    public interface INotificationService
    {
        Task SendOrderNotificationAsync(OrderDto order, NotificationType type);
        Task SendUserNotificationAsync(string userId, string message, NotificationType type);
    }

    public enum NotificationType
    {
        OrderPlaced,
        OrderConfirmed,
        OrderShipped,
        OrderDelivered,
        PaymentSuccessful,
        PaymentFailed
    }
}
