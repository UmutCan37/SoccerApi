using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.PlayerDto;
using SoccerApi.DtoLayer.Dtos.TeamDto;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PlayerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PlayerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Player/WithDetails");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = responseMessage.Content.ReadAsStringAsync().Result;
                var values = JsonConvert.DeserializeObject<List<ResultPlayerDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreatePlayer()
        {
            var client = _httpClientFactory.CreateClient();
            var teamResponse = await client.GetAsync("https://localhost:7094/api/Team");
            if (teamResponse.IsSuccessStatusCode)
            {
                var teamJson = await teamResponse.Content.ReadAsStringAsync();
                var teams = JsonConvert.DeserializeObject<List<ResultTeamDto>>(teamJson);
                ViewBag.Teams = teams;
            }
            return View();
            
        }
        [HttpPost]
        public async Task<IActionResult> CreatePlayer(CreatePlayerDto createPlayerDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createPlayerDto);
            StringContent stringContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7094/api/Player", stringContent);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdatePlayer(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7094/api/Player/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var player = JsonConvert.DeserializeObject<UpdatePlayerDto>(json);

            var teamResponse = await client.GetAsync("https://localhost:7094/api/Team");
            if (teamResponse.IsSuccessStatusCode)
            {
                var teamJson = await teamResponse.Content.ReadAsStringAsync();
                var teams = JsonConvert.DeserializeObject<List<ResultTeamDto>>(teamJson);
                ViewBag.Teams = teams;
            }
            return View(player);
        }
        [HttpPost]
        public async Task<IActionResult> UpdatePlayer(UpdatePlayerDto updatePlayerDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updatePlayerDto);
            StringContent stringContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7094/api/Player", stringContent);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"https://localhost:7094/api/Player/{id}");
            return RedirectToAction("Index");
        }
    }
}
