namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Payment initiation DTO
    /// </summary>
    public class PaymentInitiateDto
    {
        public string PaymentUrl { get; set; }
        public string MerchantId { get; set; }
        public string OrderId { get; set; }
        public string OrderAmount { get; set; }
        public string OrderCurrency { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public string Signature { get; set; }
    }

    /// <summary>
    /// Payment callback DTO from payment gateway
    /// </summary>
    public class PaymentCallbackDto
    {
        public int OrderId { get; set; }
        public string OrderAmount { get; set; }
        public string ReferenceId { get; set; }
        public string TxStatus { get; set; }
        public string PaymentMode { get; set; }
        public string TxMsg { get; set; }
        public string TxTime { get; set; }
        public string Signature { get; set; }
    }

    /// <summary>
    /// Payment verification result DTO
    /// </summary>
    public class PaymentVerificationDto
    {
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
        public int OrderId { get; set; }
        public string TransactionId { get; set; }
        public string PaymentStatus { get; set; }
    }
}
