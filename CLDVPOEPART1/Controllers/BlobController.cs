using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLDVPOEPART1.Controllers
{
    public class BlobController : Controller
    {
        private readonly BlobServiceClient _blobServiceClient;
        private const string ContainerName = "images";

        public BlobController(BlobServiceClient blobServiceClient)
        {
            _blobServiceClient = blobServiceClient;
            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            containerClient.CreateIfNotExists();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
            var blobUris = new List<Uri>();
            await foreach (BlobItem blob in containerClient.GetBlobsAsync())
            {
                var blobClient = containerClient.GetBlobClient(blob.Name);
                blobUris.Add(blobClient.Uri);
            }
            return View(blobUris);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null)
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
                var blobClient = containerClient.GetBlobClient(file.FileName);
                await blobClient.UploadAsync(file.OpenReadStream(), true);
            }
            return RedirectToAction("Index");
        }
    }
}