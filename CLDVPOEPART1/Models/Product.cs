using Azure.Data.Tables;

namespace CLDVPOEPART1.Models
{
    public class Product : ITableEntity
    {
        public string PartitionKey { get; set; } = "Product";
        public string RowKey { get; set; } // e.g., Guid.NewGuid().ToString()
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public Azure.ETag ETag { get; set; }
    }
}