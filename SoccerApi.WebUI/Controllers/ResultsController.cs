using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using SoccerApi.DtoLayer.Dtos.WeekDto;
using System.Threading.Tasks;

namespace SoccerApi.WebUI.Controllers
{
    public class ResultsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ResultsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int? weekId)
        {
            var client = _httpClientFactory.CreateClient();
            

            var weekResponse = await client.GetAsync("https://localhost:7094/api/Week");
            var weeks = new List<ResultWeekDto>();
            if (weekResponse.IsSuccessStatusCode)
            {
                var weekJson = await weekResponse.Content.ReadAsStringAsync();
                weeks = JsonConvert.DeserializeObject<List<ResultWeekDto>>(weekJson);
            }

            List<ResultFixtureDto> fixtures = new List<ResultFixtureDto>();
            if (weekId.HasValue)
            {
                var fixtureResponse = await client.GetAsync($"https://localhost:7094/api/Fixture/ByWeek/{weekId}");
                if (fixtureResponse.IsSuccessStatusCode)
                {
                    var fixtureJson = await fixtureResponse.Content.ReadAsStringAsync();
                    fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(fixtureJson);
                }
            }
            else
            {
                var fixtureResponse = await client.GetAsync("https://localhost:7094/api/Fixture/WithDetails");
                if (fixtureResponse.IsSuccessStatusCode)
                {
                    var fixtureJson = await fixtureResponse.Content.ReadAsStringAsync();
                    fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(fixtureJson);
                }
            }

            ViewBag.Weeks = weeks;
            ViewBag.SelectedWeekId = weekId;
            return View(fixtures);
        }
    }
}
