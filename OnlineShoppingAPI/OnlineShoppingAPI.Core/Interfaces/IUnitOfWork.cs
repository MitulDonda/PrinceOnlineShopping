using System;
using System.Threading.Tasks;
using OnlineShoppingAPI.Core.Entities;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Unit of Work pattern interface for transaction management
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Product> Products { get; }
        IRepository<Category> Categories { get; }
        IRepository<ProductImage> ProductImages { get; }
        IRepository<Color> Colors { get; }
        IRepository<ProductColor> ProductColors { get; }
        IRepository<Order> Orders { get; }
        IRepository<OrderDetail> OrderDetails { get; }
        IRepository<PaymentTransaction> PaymentTransactions { get; }
        IRepository<ProductReview> ProductReviews { get; }
        IProductRepository CustomProducts { get; }
        IOrderRepository CustomOrders { get; }
        ICategoryRepository CustomCategories { get; }

        Task<int> SaveChangesAsync();
    }
}
