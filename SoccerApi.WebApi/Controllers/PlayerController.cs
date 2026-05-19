using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.PlayerDto;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayerController : ControllerBase
    {
        private readonly IPlayerService _playerService;

        public PlayerController(IPlayerService playerService)
        {
            _playerService = playerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlayer()
        {
            var players = await _playerService.GetAllPlayerAsync();
            return Ok(players);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdPlayer(int id)
        {
            var player = await _playerService.GetByIdPlayerAsync(id);
            return Ok(player);
        }

        [HttpPost]
        public async Task<IActionResult> InsertPlayer(CreatePlayerDto dto)
        {
            await _playerService.InsertPlayerAsync(dto);
            return Ok("Oyuncu eklendi.");
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePlayer(UpdatePlayerDto dto)
        {
            await _playerService.UpdatePlayerAsync(dto);
            return Ok("Oyuncu güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(int id)
        {
            await _playerService.DeletePlayerAsync(id);
            return Ok("Oyuncu silindi.");
        }
        [HttpGet("WithDetails")]
        public async Task<IActionResult> GetPlayersWithDetails()
        {
            var players = await _playerService.GetPlayersWithDetailsAsync();
            return Ok(players);
        }
    }
}
