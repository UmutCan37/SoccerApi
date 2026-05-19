using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.MatchEventDto;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchEventController : ControllerBase
    {
        private readonly IMatchEventService _matchEventService;

        public MatchEventController(IMatchEventService matchEventService)
        {
            _matchEventService = matchEventService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMatchEvent()
        {
            var matchEvents = await _matchEventService.GetAllMatchEventAsync();
            return Ok(matchEvents);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdMatchEvent(int id)
        {
            var matchEvent = await _matchEventService.GetByIdMatchEventAsync(id);
            return Ok(matchEvent);
        }

        [HttpPost]
        public async Task<IActionResult> InsertMatchEvent(CreateMatchEventDto dto)
        {
            await _matchEventService.InsertMatchEventAsync(dto);
            return Ok("Maç olayı eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMatchEvent(UpdateMatchEventDto dto)
        {
            await _matchEventService.UpdateMatchEventAsync(dto);
            return Ok("Maç olayı güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMatchEvent(int id)
        {
            await _matchEventService.DeleteMatchEventAsync(id);
            return Ok("Maç olayı silindi.");
        }
        [HttpGet("WithDetails")]
        public async Task<IActionResult> GetMatchEventsWithDetails()
        {
            var matchEvents = await _matchEventService.GetMatchEventsWithDetailsAsync();
            return Ok(matchEvents);
        }
    }
}
