using Azure;
using Azure.Data.Tables;

namespace ABC.API.Models
{
    public class CustomerEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "CUSTOMER";   // Groups all customers
        public string RowKey { get; set; } = Guid.NewGuid().ToString(); // Unique ID
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";

        // Required by ITableEntity
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
