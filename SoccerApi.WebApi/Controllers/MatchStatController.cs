using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.MatchStatDto;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchStatController : ControllerBase
    {
        private readonly IMatchStatService _matchStatService;

        public MatchStatController(IMatchStatService matchStatService)
        {
            _matchStatService = matchStatService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMatchStat()
        {
            var matchStats = await _matchStatService.GetAllMatchStatAsync();
            return Ok(matchStats);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdMatchStat(int id)
        {
            var matchStat = await _matchStatService.GetByIdMatchStatAsync(id);
            return Ok(matchStat);
        }

        [HttpPost]
        public async Task<IActionResult> InsertMatchStat(CreateMatchStatDto dto)
        {
            await _matchStatService.InsertMatchStatAsync(dto);
            return Ok("Maç istatistiği eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMatchStat(UpdateMatchStatDto dto)
        {
            await _matchStatService.UpdateMatchStatAsync(dto);
            return Ok("Maç istatistiği güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatchStat(int id)
        {
            await _matchStatService.DeleteMatchStatAsync(id);
            return Ok("Maç istatistiği silindi.");
        }
        [HttpGet("WithDetails")]
        public async Task<IActionResult> GetMatchStatsWithDetails()
        {
            var matchStats = await _matchStatService.GetMatchStatsWithDetailsAsync();
            return Ok(matchStats);
        }
    }
}
