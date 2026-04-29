using System;

namespace OnlineShoppingAPI.Core.Entities
{
    /// <summary>
    /// Represents payment transaction details
    /// </summary>
    public class PaymentTransaction : BaseEntity
    {
        public int OrderId { get; set; }
        public string TransactionId { get; set; }
        public string GatewayResponse { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string PaymentMode { get; set; }
        public DateTime TransactionDate { get; set; }
        public string ErrorMessage { get; set; }

        // Navigation Properties
        public virtual Order Order { get; set; }
    }
}
