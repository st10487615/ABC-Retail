using ABC.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace ABC.Web.Controllers
{
    public class CustomersController : Controller
    {
        private readonly HttpClient _http;

        public CustomersController(IHttpClientFactory factory, IConfiguration config)
        {
            _http = factory.CreateClient("api");
            _http.BaseAddress = new Uri(config["ApiBaseUrl"]);
        }

        public async Task<IActionResult> Index()
        {
            var customers = await _http.GetFromJsonAsync<List<CustomerModel>>("api/customers");
            return View(customers);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CustomerModel model)
        {
            var response = await _http.PostAsJsonAsync("api/customers", model);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Error creating customer");
            return View(model);
        }
    }
}
