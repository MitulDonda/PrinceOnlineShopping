namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Product review DTO
    /// </summary>
    public class ProductReviewDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; }
        public string Comment { get; set; }
        public DateTime ReviewDate { get; set; }
    }

    /// <summary>
    /// Create review DTO
    /// </summary>
    public class CreateReviewDto
    {
        public int ProductId { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; }
        public string Comment { get; set; }
    }
}
