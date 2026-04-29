using System.Collections.Generic;

namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Category DTO
    /// </summary>
    public class CategoryDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// Category with products DTO
    /// </summary>
    public class CategoryWithProductsDto
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public List<ProductDto> Products { get; set; } = new();
    }

    /// <summary>
    /// Create category DTO
    /// </summary>
    public class CreateCategoryDto
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
    }
}
