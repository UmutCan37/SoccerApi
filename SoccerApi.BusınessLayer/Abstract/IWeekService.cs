using SoccerApi.DtoLayer.Dtos.WeekDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface IWeekService
    {
        Task<List<ResultWeekDto>> GetAllWeekAsync();
        Task<GetByIdWeekDto> GetByIdWeekAsync(int id);
        Task InsertWeekAsync(CreateWeekDto dto);
        Task UpdateWeekAsync(UpdateWeekDto dto);
        Task DeleteWeekAsync(int id);

        Task<List<ResultWeekDto>> GetWeeksWithDetailsAsync();
    }
}
