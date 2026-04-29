using System.Collections.Generic;
using System.Threading.Tasks;
using OnlineShoppingAPI.Core.Entities;

namespace OnlineShoppingAPI.Core.Interfaces
{
    /// <summary>
    /// Category repository interface
    /// </summary>
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<Category>> GetActiveCategoriesAsync();
        Task<Category> GetCategoryWithProductsAsync(int categoryId);
    }
}
