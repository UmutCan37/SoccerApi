using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.SeasonDto;
using SoccerApi.EntityLayer.Entities;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SeasonController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public SeasonController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Season");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultSeasonDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateSeason()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateSeason(CreateSeasonDto createSeasonDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createSeasonDto);
            StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7094/api/Season", stringContent);
            return RedirectToAction("Index");

        }
        [HttpGet]
        public async Task<IActionResult> UpdateSeason(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7094/api/Season/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var season =JsonConvert.DeserializeObject<GetByIdSeasonDto>(json);
            return View(season);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateSeason(UpdateSeasonDto updateSeasonDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateSeasonDto);
            StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7094/api/Season", stringContent);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteSeason(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"https://localhost:7094/api/Season/{id}");
            return RedirectToAction("Index");
        }
    }
}
