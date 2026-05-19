using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.TeamDto;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TeamController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public TeamController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7094/api/Team");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = responseMessage.Content.ReadAsStringAsync().Result;
                var values = JsonConvert.DeserializeObject<List<ResultTeamDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateTeam()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateTeam(CreateTeamDto createTeamDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(createTeamDto);
            StringContent stringContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://localhost:7094/api/Team", stringContent);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> UpdateTeam(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7094/api/Team/{id}");
            var json = await response.Content.ReadAsStringAsync();
            var team = JsonConvert.DeserializeObject<GetByIdTeamDto>(json);
            return View(team);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateTeam(UpdateTeamDto updateTeamDto)
        {
            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(updateTeamDto);
            StringContent stringContent = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PutAsync("https://localhost:7094/api/Team", stringContent);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> DeleteTeam(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"https://localhost:7094/api/Team/{id}");
            return RedirectToAction("Index");
        }
    }
}
