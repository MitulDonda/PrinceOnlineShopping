using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OnlineShoppingAPI.Core.Entities;
using OnlineShoppingAPI.Core.Dtos;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Order repository interface with specialized queries
    /// </summary>
    public interface IOrderRepository : IRepository<Order>
    {
        Task<OrderDto> GetOrderDetailsAsync(int orderId);
        Task<List<OrderDto>> GetUserOrdersAsync(string userId);
        Task<Order> CreateOrderAsync(CreateOrderDto createOrderDto, string userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<bool> CancelOrderAsync(int orderId);
        Task<int> GetTotalOrdersCountAsync(DateTime startDate, DateTime endDate, bool? isCancelled = null);
        Task<decimal> GetTotalRevenueAsync(DateTime startDate, DateTime endDate);
    }
}
