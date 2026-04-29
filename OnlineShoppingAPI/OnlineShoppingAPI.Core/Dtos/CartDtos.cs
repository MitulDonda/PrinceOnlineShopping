namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Shopping cart item DTO
    /// </summary>
    public class CartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// Shopping cart DTO
    /// </summary>
    public class CartDto
    {
        public List<CartItemDetailDto> Items { get; set; } = new();
        public decimal SubTotal { get; set; }
        public decimal ShippingCharge { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal GrandTotal { get; set; }
    }

    /// <summary>
    /// Detailed cart item
    /// </summary>
    public class CartItemDetailDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal { get; set; }
    }
}
