using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using SoccerApi.DtoLayer.Dtos.MatchEventDto;
using SoccerApi.DtoLayer.Dtos.PlayerDto;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MatchEventController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MatchEventController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/MatchEvent/WithDetails");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMatchEventDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CreateMatchEvent()
        {
            
            var client = _httpClientFactory.CreateClient();

            var fixtureResponse = await client.GetAsync("https://localhost:7094/api/Fixture");
            var fixtureJson = await fixtureResponse.Content.ReadAsStringAsync();
            var fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(fixtureJson);
            ViewBag.Fixtures = fixtures;
            var playerResponse = await client.GetAsync("https://localhost:7094/api/Player");
            var playerJson = await playerResponse.Content.ReadAsStringAsync();
            var players = JsonConvert.DeserializeObject<List<ResultPlayerDto>>(playerJson);
            ViewBag.Players = players;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMatchEvent(CreateMatchEventDto createMatchEventDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createMatchEventDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PostAsync("https://localhost:7094/api/MatchEvent", stringContent);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateMatchEvent(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var fixtureResponse = await client.GetAsync("https://localhost:7094/api/Fixture");
            var fixtureJson = await fixtureResponse.Content.ReadAsStringAsync();
            var fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(fixtureJson);
            ViewBag.Fixtures = fixtures;
            var playerResponse = await client.GetAsync("https://localhost:7094/api/Player");
            var playerJson = await playerResponse.Content.ReadAsStringAsync();
            var players = JsonConvert.DeserializeObject<List<ResultPlayerDto>>(playerJson);
            ViewBag.Players = players;
            var response = await client.GetAsync($"https://localhost:7094/api/MatchEvent/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var matchEvent = JsonConvert.DeserializeObject<UpdateMatchEventDto>(json);
            return View(matchEvent);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMatchEvent(UpdateMatchEventDto updateMatchEventDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateMatchEventDto);
            var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7094/api/MatchEvent", stringContent);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteMatchEvent(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync($"https://localhost:7094/api/MatchEvent/{id}");
            return RedirectToAction("Index");
        }
    }
}
