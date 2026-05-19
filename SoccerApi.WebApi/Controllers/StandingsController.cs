using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandingsController : ControllerBase
    {
        private readonly IStandingsService _standingsService;

        public StandingsController(IStandingsService standingsService)
        {
            _standingsService = standingsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStandings()
        {
            var standings = await _standingsService.GetStandingsAsync();
            return Ok(standings);
        }
    }
}
