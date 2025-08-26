using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace ABC.API.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _container;

        public BlobService(BlobServiceClient client, IConfiguration config)
        {
            _container = client.GetBlobContainerClient(config["BlobContainer"]);
            _container.CreateIfNotExists();
            _container.SetAccessPolicy(PublicAccessType.Blob); // makes blobs accessible by URL
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            string blobName = $"{Guid.NewGuid()}_{file.FileName}";
            var blobClient = _container.GetBlobClient(blobName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobName; // return blob name (we’ll save it in Table)
        }

        public string GetUrl(string blobName) =>
            _container.GetBlobClient(blobName).Uri.ToString();
    }
}
