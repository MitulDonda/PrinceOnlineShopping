using System;
using System.Collections.Generic;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents a product in the online shopping system
    /// </summary>
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string FullDescription { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public string SKU { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Foreign Keys
        public int CategoryId { get; set; }
        public Gender Gender { get; set; }

        // Navigation Properties
        public virtual Category Category { get; set; }
        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public virtual ICollection<ProductColor> ProductColors { get; set; } = new List<ProductColor>();
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public virtual ICollection<ProductReview> Reviews { get; set; } = new List<ProductReview>();

        public decimal GetDiscountedPrice() => Price - (Price * Discount / 100);
    }

    public enum Gender
    {
        Male,
        Female,
        Unisex
    }
}
