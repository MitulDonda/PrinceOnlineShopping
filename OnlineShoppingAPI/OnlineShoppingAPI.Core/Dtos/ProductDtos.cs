using System;
using System.Collections.Generic;

namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Product DTO for listing view
    /// </summary>
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountedPrice { get; set; }
        public string SKU { get; set; }
        public int StockQuantity { get; set; }
        public Gender Gender { get; set; }
        public CategoryDto Category { get; set; }
        public ProductImageDto PrimaryImage { get; set; }
    }

    /// <summary>
    /// Product detail DTO with full information
    /// </summary>
    public class ProductDetailDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountedPrice { get; set; }
        public string SKU { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public Gender Gender { get; set; }
        public CategoryDto Category { get; set; }
        public List<ProductImageDto> Images { get; set; } = new();
        public List<ColorDto> AvailableColors { get; set; } = new();
        public List<ProductReviewDto> Reviews { get; set; } = new();
    }

    /// <summary>
    /// Create product DTO for admin panel
    /// </summary>
    public class CreateProductDto
    {
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string SKU { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public Gender Gender { get; set; }
    }

    /// <summary>
    /// Update product DTO
    /// </summary>
    public class UpdateProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string SKU { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public Gender Gender { get; set; }
    }
}
