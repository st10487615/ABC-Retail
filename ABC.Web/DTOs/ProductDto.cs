namespace ABC.Web.Models
{
    public class ProductDto
    {
        public string PartitionKey { get; set; } = "";
        public string RowKey { get; set; } = "";
        public string Name { get; set; } = "";
        public string Sku { get; set; } = "";
        public decimal Price { get; set; }
        public string? ImageBlobName { get; set; }
    }
}
