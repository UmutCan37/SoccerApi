using AutoMapper;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.TeamDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Concrete
{
    public class TeamManager : ITeamService
    {
            private readonly ITeamDal _teamDal;
            private readonly IMapper _mapper;

            public TeamManager(ITeamDal teamDal, IMapper mapper)
            {
                _teamDal = teamDal;
                _mapper = mapper;
            }

            public async Task<List<ResultTeamDto>> GetAllTeamAsync()
            {
                var teams = await _teamDal.GetAllAsync();
                return _mapper.Map<List<ResultTeamDto>>(teams);
            }

            public async Task<GetByIdTeamDto> GetByIdTeamAsync(int id)
            {
                var team = await _teamDal.GetByIdAsync(id);
                return _mapper.Map<GetByIdTeamDto>(team);
            }

            public async Task InsertTeamAsync(CreateTeamDto dto)
            {
                var team = _mapper.Map<Team>(dto);
                await _teamDal.InsertAsync(team);
            }

            public async Task UpdateTeamAsync(UpdateTeamDto dto)
            {
                var team = _mapper.Map<Team>(dto);
                await _teamDal.UpdateAsync(team);
            }

            public async Task DeleteTeamAsync(int id)
            {
                await _teamDal.DeleteAsync(id);
            }
        }
}
