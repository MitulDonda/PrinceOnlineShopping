using System;
using System.Collections.Generic;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents a customer order
    /// </summary>
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; }
        public string UserId { get; set; }
        public DateTime OrderPlacedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public decimal OrderTotal { get; set; }
        public int TotalItems { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentMethod PaymentMethod { get; set; }

        // Billing & Shipping Address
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
        public DateTime? CancelledDate { get; set; }

        // Navigation Properties
        public virtual User User { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
        public virtual PaymentTransaction PaymentTransaction { get; set; }
    }

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }

    public enum PaymentStatus
    {
        Pending,
        Completed,
        Failed,
        Refunded
    }

    public enum PaymentMethod
    {
        CreditCard,
        Debit,
        NetBanking,
        UPI,
        COD,
        Wallet
    }
}
