using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.WeekDto;

namespace SoccerApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeekController : ControllerBase
    {
        private readonly IWeekService _weekService;

        public WeekController(IWeekService weekService)
        {
            _weekService = weekService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllWeek()
        {
            var values = await _weekService.GetAllWeekAsync();
            return Ok(values);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdWeek(int id)
        {
            var value = await _weekService.GetByIdWeekAsync(id);
            return Ok(value);
        }
        [HttpPost]
        public async Task<IActionResult> InsertWeek(CreateWeekDto dto)
        {
            await _weekService.InsertWeekAsync(dto);
            return Ok("Hafta Eklendi");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateWeek(UpdateWeekDto dto)
        {
            await _weekService.UpdateWeekAsync(dto);
            return Ok("Hafta Güncellendi");
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWeek(int id)
        {
            await _weekService.DeleteWeekAsync(id);
            return Ok("Hafta Silindi");
        }
        [HttpGet("WithDetails")]
        public async Task<IActionResult> GetWeeksWithDetails()
        {
            var weeks = await _weekService.GetWeeksWithDetailsAsync();
            return Ok(weeks);
        }
    }
}
