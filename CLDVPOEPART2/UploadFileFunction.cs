using Azure.Storage.Files.Shares;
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
    public class UploadFileFunction
    {
        private readonly ILogger _logger;

        public UploadFileFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<UploadFileFunction>();
        }

        [Function("UploadToFile")]
        public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("Uploading to File Storage.");

            try
            {
                
                var parser = await MultipartFormDataParser.ParseAsync(req.Body);
                var file = parser.Files.FirstOrDefault(f => f.Name == "file");  // Assumes form field name "file"

                if (file == null)
                {
                    var noFileResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                    await noFileResponse.WriteStringAsync("No file provided.");
                    return noFileResponse;
                }

               
                var connectionString = Environment.GetEnvironmentVariable("AzureStorageConnectionString");
                var shareClient = new ShareClient(connectionString, "contracts");
                await shareClient.CreateIfNotExistsAsync();
                var directoryClient = shareClient.GetDirectoryClient("dummies");
                await directoryClient.CreateIfNotExistsAsync();

                var fileClient = directoryClient.GetFileClient(file.FileName);
                await using var stream = file.Data;
                stream.Position = 0;  
                await fileClient.CreateAsync(stream.Length);
                await fileClient.UploadRangeAsync(new Azure.HttpRange(0, stream.Length), stream);

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteStringAsync("File uploaded.");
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