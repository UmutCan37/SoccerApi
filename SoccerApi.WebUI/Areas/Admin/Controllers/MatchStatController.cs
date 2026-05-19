using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using SoccerApi.DtoLayer.Dtos.MatchStatDto;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MatchStatController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MatchStatController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/MatchStat/WithDetails");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMatchStatDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CreateMatchStat()
        {
            var client = _httpClientFactory.CreateClient();
            var fixtureResponse = await client.GetAsync("https://localhost:7094/api/Fixture");
            if (fixtureResponse.IsSuccessStatusCode)
            {
                var fixtureJson = await fixtureResponse.Content.ReadAsStringAsync();
                var fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(fixtureJson);
                ViewBag.Fixtures = fixtures;
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatchStat(CreateMatchStatDto createMatchStatDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createMatchStatDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("https://localhost:7094/api/MatchStat", stringContent);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateMatchStat(int id)
        {
            var client = _httpClientFactory.CreateClient();

            var statResponse = await client.GetAsync($"https://localhost:7094/api/MatchStat/{id}");
            var json = await statResponse.Content.ReadAsStringAsync();
            var matchStat = JsonConvert.DeserializeObject<UpdateMatchStatDto>(json);

            var fixtureResponse = await client.GetAsync("https://localhost:7094/api/Fixture");
            if (fixtureResponse.IsSuccessStatusCode)
            {
                var fixtureJson = await fixtureResponse.Content.ReadAsStringAsync();
                var fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(fixtureJson);
                ViewBag.Fixtures = fixtures;
            }

            return View(matchStat);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMatchStat(UpdateMatchStatDto updateMatchStatDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateMatchStatDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/MatchStat", stringContent);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteMatchStat(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync($"https://localhost:7094/api/MatchStat/{id}");
            return RedirectToAction("Index");
        }
    }
}
