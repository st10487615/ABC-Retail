using ABC.API.Dtos;
using ABC.API.Models;
using ABC.API.Repositories;
using ABC.API.Services;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Microsoft.AspNetCore.Mvc;

namespace ABC.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly TableClient _tableClient;
        private readonly BlobContainerClient _blobContainer;
        private readonly QueueClient _queue;
        private readonly FileLogger _fileLogger;
        private readonly ProductRepository _repo;

        public ProductsController(
            TableServiceClient tableServiceClient,
            BlobServiceClient blobServiceClient,
            QueueClient queueClient,
            FileLogger fileLogger,
            IConfiguration config,
            ProductRepository repo)   // ✅ inject repository
        {
            _tableClient = tableServiceClient.GetTableClient("Products");
            _tableClient.CreateIfNotExists();

            _blobContainer = blobServiceClient.GetBlobContainerClient(config["BlobContainer"]);
            _blobContainer.CreateIfNotExists();

            _queue = queueClient;
            _fileLogger = fileLogger;
            _repo = repo;
        }

        [HttpGet]   // ✅ now properly mapped
        public async Task<IActionResult> GetAll()
        {
            var products = await _repo.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("logs")]
        public async Task<IActionResult> GetLogs()
        {
            var files = await _fileLogger.ListFilesAsync();
            return Ok(files);
        }

        [HttpGet("logs/{fileName}")]
        public async Task<IActionResult> GetLogFile(string fileName)
        {
            var content = await _fileLogger.ReadFileAsync(fileName);
            return Ok(new { fileName, content });
        }

        [HttpGet("image/{blobName}")]
        public async Task<IActionResult> GetImage(string blobName)
        {
            var blob = _blobContainer.GetBlobClient(blobName);
            if (!await blob.ExistsAsync()) return NotFound();

            var props = await blob.GetPropertiesAsync();
            var contentType = props.Value.ContentType ?? "application/octet-stream";

            var stream = await blob.OpenReadAsync();
            return File(stream, contentType);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ProductCreateDto dto)
        {
            var product = new ProductEntity
            {
                RowKey = Guid.NewGuid().ToString(),
                PartitionKey = "PRODUCT",
                Name = dto.Name,
                Sku = dto.Sku,
                Price = dto.Price
            };

            if (dto.Image != null)
            {
                var blob = _blobContainer.GetBlobClient(dto.Image.FileName);
                using var stream = dto.Image.OpenReadStream();
                await blob.UploadAsync(stream, overwrite: true);

                product.ImageBlobName = dto.Image.FileName;
            }

            await _tableClient.AddEntityAsync(product);
            await _queue.SendMessageAsync($"New product created: {product.Name}");
            await _fileLogger.AppendLogAsync("ProductLog.txt", $"Product created: {product.Name}, Price: {product.Price}");

            return Ok(new { message = "Product created successfully" });
        }
    }
}
