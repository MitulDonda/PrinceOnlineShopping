using System;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents product reviews and ratings
    /// </summary>
    public class ProductReview : BaseEntity
    {
        public int ProductId { get; set; }
        public string UserId { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }
        public bool IsApproved { get; set; }

        // Navigation Properties
        public virtual Product Product { get; set; }
        public virtual User User { get; set; }
    }
}
