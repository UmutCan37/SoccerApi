using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.StandingsDto;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Controllers
{
    public class StandingsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public StandingsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7094/api/Standings");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var standings = JsonConvert.DeserializeObject<List<StandingsDto>>(json);
                return View(standings);
            }
            return View();
        }
    }
}
