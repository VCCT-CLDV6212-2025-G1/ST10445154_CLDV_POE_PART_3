using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace CLDVPOEPART2
{
    public class ProcessQueueFunction
    {
        private readonly ILogger _logger;

        public ProcessQueueFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<ProcessQueueFunction>();
        }

        [Function("WriteToQueue")]
        [QueueOutput("orders", Connection = "AzureStorageConnectionString")]
        public async Task<string> SendMessage(
            [Microsoft.Azure.WebJobs.HttpTrigger(Microsoft.Azure.WebJobs.Extensions.Http.AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();

            // Optionally, you can log or validate the requestBody here

            return requestBody;
        }

        [Function("ProcessOrder")]
        public void ProcessOrder(
            [QueueTrigger("orders", Connection = "AzureStorageConnectionString")] string message)
        {
            _logger.LogInformation($"Processing transaction: {message}");
            // Your logic here
        }
    }
}
