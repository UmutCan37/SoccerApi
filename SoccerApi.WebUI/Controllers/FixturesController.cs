using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Controllers
{
    public class FixturesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FixturesController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync("https://localhost:7094/api/Fixture/Upcoming");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(json);
                return View(fixtures);
            }
            return View(new List<ResultFixtureDto>());
        }
    }
}
