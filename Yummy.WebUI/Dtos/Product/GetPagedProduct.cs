namespace Yummy.WebUI.Dtos.Product
{
    public class GetPagedProduct
    {
        public List<ProductDto> Data { get; set; }
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int? CategoryId { get; set; }
    }
}
