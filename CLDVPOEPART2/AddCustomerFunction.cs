using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text.Json;

namespace CLDVPOEPART2
{
    public class AddCustomerFunction
    {
        private readonly ILogger _logger;

        public AddCustomerFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<AddCustomerFunction>();
        }

        [Function("AddToTable")]
        [TableOutput("DemoTable", Connection = "AzureStorageConnectionString")]
        public TableEntity Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Adding to Table Storage.");
            var requestBody = new StreamReader(req.Body).ReadToEnd();
            var data = JsonSerializer.Deserialize<Dictionary<string, object>>(requestBody);

            string partitionKey = data.ContainsKey("Type") && (string)data["Type"] == "Product" ? "Product" : "Customer";
            var entity = new TableEntity(partitionKey, Guid.NewGuid().ToString());
            foreach (var kvp in data)
            {
                if (kvp.Key != "Type") entity.Add(kvp.Key, kvp.Value);
            }

            return entity;  
        }
    }
}