using SoccerApi.DtoLayer.Dtos.MatchEventDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface IMatchEventService
    {
        Task<List<ResultMatchEventDto>> GetAllMatchEventAsync();
        Task<GetByIdMatchEventDto> GetByIdMatchEventAsync(int id);
        Task InsertMatchEventAsync(CreateMatchEventDto dto);
        Task UpdateMatchEventAsync(UpdateMatchEventDto dto);
        Task DeleteMatchEventAsync(int id);

        Task<List<ResultMatchEventDto>> GetMatchEventsWithDetailsAsync();
    }
}
