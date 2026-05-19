using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using SoccerApi.DtoLayer.Dtos.MatchEventDto;
using SoccerApi.DtoLayer.Dtos.PlayerDto;
using SoccerApi.DtoLayer.Dtos.TeamDto;

namespace SoccerApi.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();

            var fixtureResponse = await client.GetAsync("https://localhost:7094/api/Fixture/WithDetails");
            var teamResponse = await client.GetAsync("https://localhost:7094/api/Team");
            var playerResponse = await client.GetAsync("https://localhost:7094/api/Player");
            var eventResponse = await client.GetAsync("https://localhost:7094/api/MatchEvent/WithDetails");

            var fixtures = new List<ResultFixtureDto>();
            var teams = new List<ResultTeamDto>();
            var players = new List<ResultPlayerDto>();
            var events = new List<ResultMatchEventDto>();

            if (fixtureResponse.IsSuccessStatusCode)
                fixtures = JsonConvert.DeserializeObject<List<ResultFixtureDto>>(await fixtureResponse.Content.ReadAsStringAsync()) ?? new List<ResultFixtureDto>();

            if (teamResponse.IsSuccessStatusCode)
                teams = JsonConvert.DeserializeObject<List<ResultTeamDto>>(await teamResponse.Content.ReadAsStringAsync()) ?? new List<ResultTeamDto>();

            if (playerResponse.IsSuccessStatusCode)
                players = JsonConvert.DeserializeObject<List<ResultPlayerDto>>(await playerResponse.Content.ReadAsStringAsync()) ?? new List<ResultPlayerDto>();

            if (eventResponse.IsSuccessStatusCode)
                events = JsonConvert.DeserializeObject<List<ResultMatchEventDto>>(await eventResponse.Content.ReadAsStringAsync()) ?? new List<ResultMatchEventDto>();

            ViewBag.FixtureCount = fixtures.Count;
            ViewBag.TeamCount = teams.Count;
            ViewBag.PlayerCount = players.Count;
            ViewBag.EventCount = events.Count;
            ViewBag.CompletedCount = fixtures.Count(f => (int)f.Status == 2);
            ViewBag.UpcomingCount = fixtures.Count(f => (int)f.Status == 0);
            ViewBag.LastFixtures = fixtures
                    .Where(f => (int)f.Status == 2)
                    .OrderByDescending(f => f.MatchDate)
                    .Take(5)
                    .ToList();
            ViewBag.LastEvents = events.OrderByDescending(e => e.MatchEventId).Take(5).ToList();

            return View();
        }
    }
}