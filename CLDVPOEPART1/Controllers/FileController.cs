using Azure.Storage.Files.Shares;
using Microsoft.AspNetCore.Mvc;

namespace CLDVPOEPART1.Controllers
{
    public class FileController : Controller
    {
        private readonly ShareServiceClient _shareServiceClient;
        private const string ShareName = "contracts";
        private const string DirectoryName = "dummies";

        public FileController(ShareServiceClient shareServiceClient)
        {
            _shareServiceClient = shareServiceClient;
            var shareClient = _shareServiceClient.GetShareClient(ShareName);
            shareClient.CreateIfNotExists();
            var directoryClient = shareClient.GetDirectoryClient(DirectoryName);
            directoryClient.CreateIfNotExists();
        }

        [HttpGet]
        public IActionResult Index()
        {
            var shareClient = _shareServiceClient.GetShareClient(ShareName);
            var directoryClient = shareClient.GetDirectoryClient(DirectoryName);
            var files = directoryClient.GetFilesAndDirectories().Select(f => f.Name).ToList();
            return View(files);
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file != null)
            {
                var shareClient = _shareServiceClient.GetShareClient(ShareName);
                var directoryClient = shareClient.GetDirectoryClient(DirectoryName);
                var fileClient = directoryClient.GetFileClient(file.FileName);
                using var stream = file.OpenReadStream();
                fileClient.Create(stream.Length);
                await fileClient.UploadRangeAsync(new Azure.HttpRange(0, stream.Length), stream);
            }
            return RedirectToAction("Index");
        }
    }
}