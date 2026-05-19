using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using System.Text;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FixtureController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FixtureController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Fixture/WithDetails");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateFixture()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateFixture(CreateFixtureDto createFixtureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createFixtureDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("https://localhost:7094/api/Fixture", stringContent);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateFixture(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7094/api/Fixture/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var fixture = JsonConvert.DeserializeObject<UpdateFixtureDto>(json);
            return View(fixture);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFixture(UpdateFixtureDto updateFixtureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateFixtureDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/Fixture", stringContent);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteFixture(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync($"https://localhost:7094/api/Fixture/{id}");
            return RedirectToAction("Index");
        }
    }
}
