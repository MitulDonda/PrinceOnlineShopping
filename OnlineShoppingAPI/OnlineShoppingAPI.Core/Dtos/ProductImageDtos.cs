namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Product image DTO
    /// </summary>
    public class ProductImageDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
        public string AltText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsPrimary { get; set; }
    }

    /// <summary>
    /// Upload product image DTO
    /// </summary>
    public class UploadProductImageDto
    {
        public int ProductId { get; set; }
        public string ImageUrl { get; set; }
        public string AltText { get; set; }
        public bool IsPrimary { get; set; }
    }
}
