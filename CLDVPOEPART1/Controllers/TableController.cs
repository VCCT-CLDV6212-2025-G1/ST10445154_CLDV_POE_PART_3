using Azure.Data.Tables;
using CLDVPOEPART1.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLDVPOEPART1.Controllers
{
    public class TableController : Controller
    {
        private readonly TableServiceClient _tableServiceClient;
        private const string TableName = "DemoTable";

        public TableController(TableServiceClient tableServiceClient)
        {
            _tableServiceClient = tableServiceClient;
            _tableServiceClient.CreateTableIfNotExists(TableName); // Create table if not exists
        }

        // Customers
        [HttpGet]
        public IActionResult Customers()
        {
            var tableClient = _tableServiceClient.GetTableClient(TableName);
            var customers = tableClient.Query<Customer>(c => c.PartitionKey == "Customer").ToList();
            return View(customers);
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer(string Name, string Email)
        {
            var customer = new Customer { Name = Name, Email = Email };
            customer.RowKey = Guid.NewGuid().ToString();
            var tableClient = _tableServiceClient.GetTableClient(TableName);
            await tableClient.AddEntityAsync(customer);
            return RedirectToAction("Customers");
        }

        // Products
        [HttpGet]
        public IActionResult Products()
        {
            var tableClient = _tableServiceClient.GetTableClient(TableName);
            var products = tableClient.Query<Product>(p => p.PartitionKey == "Product").ToList();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(string Name, double Price, int Quantity)
        {
            var product = new Product { Name = Name, Price = Price, Quantity = Quantity };
            product.RowKey = Guid.NewGuid().ToString();
            var tableClient = _tableServiceClient.GetTableClient(TableName);
            await tableClient.AddEntityAsync(product);
            return RedirectToAction("Products");
        }   
    }
}