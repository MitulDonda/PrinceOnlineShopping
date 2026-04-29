using System;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents product images
    /// </summary>
    public class ProductImage : BaseEntity
    {
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }
        public string AltText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime UploadedDate { get; set; }

        // Navigation Properties
        public virtual Product Product { get; set; }
    }
}
