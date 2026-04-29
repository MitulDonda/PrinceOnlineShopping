namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents the relationship between products and colors
    /// </summary>
    public class ProductColor
    {
        public int ProductId { get; set; }
        public int ColorId { get; set; }

        // Navigation Properties
        public virtual Product Product { get; set; }
        public virtual Color Color { get; set; }
    }
}
