using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.FixtureDto;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FixtureController : ControllerBase
    {
        private readonly IFixtureService _fixtureService;

        public FixtureController(IFixtureService fixtureService)
        {
            _fixtureService = fixtureService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFixture()
        {
            var fixtures = await _fixtureService.GetAllFixtureAsync();
            return Ok(fixtures);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdFixture(int id)
        {
            var fixture = await _fixtureService.GetByIdFixtureAsync(id);
            return Ok(fixture);
        }

        [HttpPost]
        public async Task<IActionResult> InsertFixture(CreateFixtureDto dto)
        {
            await _fixtureService.InsertFixtureAsync(dto);
            return Ok("Maç eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateFixture(UpdateFixtureDto dto)
        {
            await _fixtureService.UpdateFixtureAsync(dto);
            return Ok("Maç güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFixture(int id)
        {
            await _fixtureService.DeleteFixtureAsync(id);
            return Ok("Maç silindi.");
        }
        [HttpGet("WithDetails")]
        public async Task<IActionResult> GetFixturesWithDetails()
        {
            var fixtures = await _fixtureService.GetFixturesWithDetailsAsync();
            return Ok(fixtures);
        }
        [HttpGet("ByWeek/{weekId}")]
        public async Task<IActionResult> GetFixturesByWeek(int weekId)
        {
            var fixtures = await _fixtureService.GetFixturesByWeekAsync(weekId);
            return Ok(fixtures);
        }

        [HttpGet("Detail/{id}")]
        public async Task<IActionResult> GetFixtureByIdWithDetails(int id)
        {
            var fixture = await _fixtureService.GetFixtureByIdWithDetailsAsync(id);
            return Ok(fixture);
        }

        [HttpGet("Upcoming")]
        public async Task<IActionResult> GetUpcomingFixtures()
        {
            var fixtures = await _fixtureService.GetUpcomingFixturesAsync();
            return Ok(fixtures);
        }

        [HttpGet("Last5/{teamId}")]
        public async Task<IActionResult> GetLast5FixturesByTeam(int teamId)
        {
            var fixtures = await _fixtureService.GetLast5FixturesByTeamAsync(teamId);
            return Ok(fixtures);
        }
    }
}
