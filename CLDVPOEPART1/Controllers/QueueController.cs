using Azure.Storage.Queues;
using CLDVPOEPART1.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLDVPOEPART1.Controllers
{
    public class QueueController : Controller
    {
        private readonly QueueServiceClient _queueServiceClient;
        private const string QueueName = "orders";

        public QueueController(QueueServiceClient queueServiceClient)
        {
            _queueServiceClient = queueServiceClient;
            var queueClient = _queueServiceClient.GetQueueClient(QueueName);
            queueClient.CreateIfNotExists();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var queueClient = _queueServiceClient.GetQueueClient(QueueName);
            var response = await queueClient.PeekMessagesAsync(10);
            var messages = response.Value;
            var messageTexts = messages.Select(m => m.MessageText).ToList();
            return View(messageTexts);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(OrderMessage orderMessage)
        {
            var queueClient = _queueServiceClient.GetQueueClient(QueueName);
            await queueClient.SendMessageAsync(orderMessage.Message);
            return RedirectToAction("Index");
        }
    }
}