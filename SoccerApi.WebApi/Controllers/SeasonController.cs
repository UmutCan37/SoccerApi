using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.SeasonDto;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeasonController : ControllerBase
    {
        private readonly ISeasonService _seasonService;

        public SeasonController(ISeasonService seasonService)
        {
            _seasonService = seasonService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllSeason()
        {
            var values = await _seasonService.GetAllSeasonAsync();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdSeason(int id)
        {
            var value = await _seasonService.GetByIdSeasonAsync(id);
            return Ok(value);
        }
        [HttpPost]
        public async Task<IActionResult> InsertSeason(CreateSeasonDto dto)
        {
            await _seasonService.InsertSeasonAsync(dto);
            return Ok("Sezon Eklendi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateSeason(UpdateSeasonDto dto)
        {
            await _seasonService.UpdateSeasonAsync(dto);
            return Ok("Sezon Güncellendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSeason(int id)
        {
            await _seasonService.DeleteSeasonAsync(id);
            return Ok("Sezon Silindi");
        }
    }
}
