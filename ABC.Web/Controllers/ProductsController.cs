using System.Net.Http.Headers;
using System.Net.Http.Json;
using ABC.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ABC.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public ProductsController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        private HttpClient Api() => _httpClientFactory.CreateClient("Api");

        // List all products (from Table Storage via API)

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var items = await Api().GetFromJsonAsync<List<ProductDto>>("api/products");
            ViewBag.ApiBase = _config["ApiBaseUrl"];
            return View(items ?? new List<ProductDto>());
        }

        // Show create form
        public IActionResult Create() => View(new ProductCreateVm());

        // Post to API (multipart form-data) to create product + upload image
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(vm.Name), "Name");
            content.Add(new StringContent(vm.Sku), "Sku");
            content.Add(new StringContent(vm.Price.ToString()), "Price");

            if (vm.Image != null && vm.Image.Length > 0)
            {
                var streamContent = new StreamContent(vm.Image.OpenReadStream());
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(vm.Image.ContentType ?? "application/octet-stream");
                content.Add(streamContent, "Image", vm.Image.FileName);
            }

            var resp = await Api().PostAsync("api/products", content);
            if (!resp.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", $"API error: {resp.StatusCode}");
                return View(vm);
            }

            return RedirectToAction(nameof(Index));
        }

        // List log files (from Azure Files via API)
        [HttpGet]
        public async Task<IActionResult> Logs()
        {
            var files = await Api().GetFromJsonAsync<List<string>>("api/products/logs");
            return View(files ?? new List<string>());
        }

        // View a single log file content
        [HttpGet]
        public async Task<IActionResult> Log(string fileName)
        {
            var resp = await Api().GetFromJsonAsync<LogContentDto>($"api/products/logs/{Uri.EscapeDataString(fileName)}");
            return View(resp ?? new LogContentDto { fileName = fileName, content = "(empty or not found)" });
        }

        public class LogContentDto
        {
            public string fileName { get; set; } = "";
            public string content { get; set; } = "";
        }
    }
}
