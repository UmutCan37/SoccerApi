using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.TeamDto;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _teamService;

        public TeamController(ITeamService teamService)
        {
            _teamService = teamService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllTeam()
        {
            var values = await _teamService.GetAllTeamAsync();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdTeam(int id)
        {
            var value = await _teamService.GetByIdTeamAsync(id);
            return Ok(value);
        }
        [HttpPost]
        public async Task<IActionResult> InsertTeam(CreateTeamDto dto)
        {
            await _teamService.InsertTeamAsync(dto);
            return Ok("Takım Eklendi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTeam(UpdateTeamDto dto)
        {
            await _teamService.UpdateTeamAsync(dto);
            return Ok("Takım Güncellendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(int id)
        {
            await _teamService.DeleteTeamAsync(id);
            return Ok("Takım Silindi");
        }
    }
}
