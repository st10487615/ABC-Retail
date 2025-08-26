using Azure.Storage.Queues;
using System.Text;

namespace ABC.API.Services
{
    public class QueueService
    {
        private readonly QueueClient _queue;

        public QueueService(QueueClient queue)
        {
            _queue = queue;
            _queue.CreateIfNotExists();
        }

        public async Task EnqueueAsync(string message)
        {
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(message));
            await _queue.SendMessageAsync(base64);
        }
    }
}
