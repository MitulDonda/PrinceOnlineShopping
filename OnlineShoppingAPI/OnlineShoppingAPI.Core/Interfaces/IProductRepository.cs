using System.Collections.Generic;
using System.Threading.Tasks;
using OnlineShoppingAPI.Core.Entities;
using OnlineShoppingAPI.Core.Dtos;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Product repository interface with specialized queries
    /// </summary>
    public interface IProductRepository : IRepository<Product>
    {
        Task<(List<ProductDto> Products, int TotalCount)> GetProductsAsync(
            int pageIndex, 
            int pageSize, 
            int? categoryId = null, 
            Gender? gender = null,
            string searchTerm = null,
            string sortBy = null);

        Task<ProductDetailDto> GetProductDetailAsync(int productId);
        Task<List<ProductDto>> GetRelatedProductsAsync(int productId, int take = 4);
        Task<List<ProductDto>> GetTopProductsByCategoryAsync(int categoryId, int take = 5);
        Task<bool> CheckStockAvailableAsync(int productId, int quantity);
        Task UpdateStockAsync(int productId, int quantity);
    }
}
