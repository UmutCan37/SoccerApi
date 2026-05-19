using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Controllers
{
    public class MatchDetailController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MatchDetailController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"https://localhost:7094/api/Fixture/Detail/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var fixture = JsonConvert.DeserializeObject<GetByIdFixtureDto>(json);
                return View(fixture);
            }
            return View();
            
        }
    }
}
