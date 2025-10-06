using Azure.Storage.Blobs;
using HttpMultipartParser;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace CLDVPOEPART2
{
    public class UploadBlobFunction
    {
        private readonly ILogger _logger;

        public UploadBlobFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<UploadBlobFunction>();
        }

        [Function("UploadToBlob")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Uploading to Blob Storage.");

            try
            {
                
                var parser = await MultipartFormDataParser.ParseAsync(req.Body);
                var file = parser.Files.FirstOrDefault(f => f.Name == "file");  

                if (file == null)
                {
                    var noFileResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await noFileResponse.WriteStringAsync("No file provided.");
                    return noFileResponse;
                }

                
                var connectionString = Environment.GetEnvironmentVariable("AzureStorageConnectionString");
                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient("images");
                await containerClient.CreateIfNotExistsAsync();

                var blobClient = containerClient.GetBlobClient(file.FileName);
                await using var stream = file.Data;
                stream.Position = 0;  
                await blobClient.UploadAsync(stream, overwrite: true);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("Blob uploaded.");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing or uploading file.");
                var errorResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await errorResponse.WriteStringAsync("Invalid form data or upload failed.");
                return errorResponse;
            }
        }
    }
}