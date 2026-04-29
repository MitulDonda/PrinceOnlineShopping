using System;
using System.Collections.Generic;
using OnlineShoppingAPI.Core.Entities;

namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Order DTO for display
    /// </summary>
    public class OrderDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string UserId { get; set; }
        public DateTime OrderPlacedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public decimal OrderTotal { get; set; }
        public int TotalItems { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public decimal ShippingCharge { get; set; }
        public bool IsCancelled { get; set; }
        public List<OrderDetailDto> OrderDetails { get; set; } = new();
    }

    /// <summary>
    /// Order detail DTO
    /// </summary>
    public class OrderDetailDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalPrice { get; set; }
        public int Quantity { get; set; }
    }

    /// <summary>
    /// Create order DTO
    /// </summary>
    public class CreateOrderDto
    {
        public List<CartItemDto> CartItems { get; set; } = new();
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}
