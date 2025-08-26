using Azure;
using Azure.Data.Tables;

namespace ABC.API.Models
{
    public class ProductEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "PRODUCT";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "";
        public string Sku { get; set; } = "";
        public decimal Price { get; set; }
        public string ImageBlobName { get; set; } = "";  // reference to Blob

        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
