using SoccerApi.DtoLayer.Dtos.TeamDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface ITeamService
    {
        Task<List<ResultTeamDto>> GetAllTeamAsync();
        Task<GetByIdTeamDto> GetByIdTeamAsync(int id);
        Task InsertTeamAsync(CreateTeamDto dto);
        Task UpdateTeamAsync(UpdateTeamDto dto);
        Task DeleteTeamAsync(int id);
    }
}
