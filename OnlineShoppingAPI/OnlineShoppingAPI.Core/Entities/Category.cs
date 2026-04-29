using System;
using System.Collections.Generic;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents a product category
    /// </summary>
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
