using SoccerApi.DtoLayer.Dtos.FixtureDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface IFixtureService
    {
        Task<List<ResultFixtureDto>> GetAllFixtureAsync();
        Task<GetByIdFixtureDto> GetByIdFixtureAsync(int id);
        Task InsertFixtureAsync(CreateFixtureDto dto);
        Task UpdateFixtureAsync(UpdateFixtureDto dto);
        Task DeleteFixtureAsync(int id);

        Task<List<ResultFixtureDto>> GetFixturesWithDetailsAsync();

        Task<List<ResultFixtureDto>> GetFixturesByWeekAsync(int weekId);
        Task<GetByIdFixtureDto> GetFixtureByIdWithDetailsAsync(int id);
        Task<List<ResultFixtureDto>> GetUpcomingFixturesAsync();
        Task<List<ResultFixtureDto>> GetLast5FixturesByTeamAsync(int teamId);
    }
}
