namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Color DTO
    /// </summary>
    public class ColorDto
    {
        public int Id { get; set; }
        public string ColorName { get; set; }
        public string ColorCode { get; set; }
    }

    /// <summary>
    /// Create color DTO
    /// </summary>
    public class CreateColorDto
    {
        public string ColorName { get; set; }
        public string ColorCode { get; set; }
    }
}
