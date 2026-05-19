using SoccerApi.DtoLayer.Dtos.MatchStatDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface IMatchStatService
    {
        Task<List<ResultMatchStatDto>> GetAllMatchStatAsync();
        Task<GetByIdMatchStatDto> GetByIdMatchStatAsync(int id);
        Task InsertMatchStatAsync(CreateMatchStatDto dto);
        Task UpdateMatchStatAsync(UpdateMatchStatDto dto);
        Task DeleteMatchStatAsync(int id);

        Task<List<ResultMatchStatDto>> GetMatchStatsWithDetailsAsync();
    }
}
