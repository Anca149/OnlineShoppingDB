namespace OnlineShoppingDB.Application.Services
{
    public class ProductFilter
    {
        public string? Term { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? OrderBy { get; set; }
        public bool Descending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? GroupBy { get; set; }
    }
}