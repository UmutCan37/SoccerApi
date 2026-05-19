using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.WeekDto;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class WeekController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public WeekController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Week/WithDetails"); if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultWeekDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateWeek()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateWeek(CreateWeekDto createWeekDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createWeekDto);
            StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7094/api/Week", stringContent);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateWeek(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7094/api/Week/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var week = JsonConvert.DeserializeObject<GetByIdWeekDto>(json);
            return View(week);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateWeek(UpdateWeekDto updateWeekDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateWeekDto);
            StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7094/api/Week", stringContent);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteWeek(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"https://localhost:7094/api/Week/{id}");
            return RedirectToAction("Index");
        }
    }
}
