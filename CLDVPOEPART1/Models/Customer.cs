using Azure.Data.Tables;
namespace CLDVPOEPART1.Models
{
    public class Customer : ITableEntity
    {
        public string PartitionKey { get; set; } = "Customer";
        public string RowKey { get; set; } // e.g., Guid.NewGuid().ToString()
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public Azure.ETag ETag { get; set; }
    }
}