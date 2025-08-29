using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using NetCoreAI_Project_02_ApiConsumeUI.Dtos;
using Newtonsoft.Json;
using System.Text;

namespace NetCoreAI_Project_02_ApiConsumeUI.Controllers
{
    
    public class CustomerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public CustomerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> CustomerList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7005/api/Customer");
            if (responseMessage.IsSuccessStatusCode) {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject < List<ResultCustomerDto>>(jsonData);
                return View(values);

            }
            return View();


        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult CreateCustomer()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createCustomerDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7005/api/Customer", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("CustomerList");
            }
            return View();
        }
        public async Task<IActionResult> DeleteCustomer(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || id.Length != 24) // Mongo ObjectId uzunluğu
                return RedirectToAction("CustomerList");

            var client = _httpClientFactory.CreateClient();
            var url = $"https://localhost:7005/api/Customer/{id}";   // <-- slash eklendi

            var resp = await client.DeleteAsync(url);

            if (resp.IsSuccessStatusCode)
                return RedirectToAction("CustomerList");

            // Hata ayıklamak için:
            var body = await resp.Content.ReadAsStringAsync();
            return Problem($"Silme başarısız: {(int)resp.StatusCode} {resp.ReasonPhrase}. Url={url}. İçerik: {body}");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateCustomer(string id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7005/api/Customer/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<GetByIdCustomerDto>(jsonData);
                return View(values);

            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Id) || dto.Id.Length != 24)
                return RedirectToAction("CustomerList");

            var client = _httpClientFactory.CreateClient();

            var url = $"https://localhost:7005/api/Customer/{dto.Id}"; // <-- id path'te

            // Body: Name/Email yeterli (API içeride Id'yi zaten path'ten alıyor)
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                dto.Name,
                dto.Email
            });

            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var resp = await client.PutAsync(url, content);

            if (resp.IsSuccessStatusCode)
                return RedirectToAction("CustomerList");

            var body = await resp.Content.ReadAsStringAsync(); // hata görmek için
            return Problem($"Güncelleme başarısız: {(int)resp.StatusCode} {resp.ReasonPhrase}. İçerik: {body}");
        }


    }
}
