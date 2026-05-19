using AutoMapper;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.FixtureDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Concrete
{
    public class FixtureManager : IFixtureService
    {
        private readonly IFixtureDal _fixtureDal;
        private readonly IMapper _mapper;

        public FixtureManager(IMapper mapper, IFixtureDal fixtureDal)
        {
            _mapper = mapper;
            _fixtureDal = fixtureDal;
        }

        public async Task DeleteFixtureAsync(int id)
        {
            await _fixtureDal.DeleteAsync(id);
        }

        public async Task<List<ResultFixtureDto>> GetAllFixtureAsync()
        {
            var values=await _fixtureDal.GetAllAsync();
            return _mapper.Map<List<ResultFixtureDto>>(values);
        }

        public async Task<GetByIdFixtureDto> GetByIdFixtureAsync(int id)
        {
            var value =await _fixtureDal.GetByIdAsync(id);
            return _mapper.Map<GetByIdFixtureDto>(value);
        }

        public async Task<GetByIdFixtureDto> GetFixtureByIdWithDetailsAsync(int id)
        {
            var value=await _fixtureDal.GetFixtureByIdWithDetailsAsync(id);
            return _mapper.Map<GetByIdFixtureDto>(value);
        }

        public async Task<List<ResultFixtureDto>> GetFixturesByWeekAsync(int weekId)
        {
            var value=await _fixtureDal.GetFixturesByWeekAsync(weekId);
            return _mapper.Map<List<ResultFixtureDto>>(value);
        }

        public async Task<List<ResultFixtureDto>> GetFixturesWithDetailsAsync()
        {
            var value=await _fixtureDal.GetFixturesWithDetailsAsync();
            return _mapper.Map<List<ResultFixtureDto>>(value);
        }

        public async Task<List<ResultFixtureDto>> GetLast5FixturesByTeamAsync(int teamId)
        {
            var value =await _fixtureDal.GetLast5FixturesByTeamAsync(teamId);
            return _mapper.Map<List<ResultFixtureDto>>(value);
        }

        public async Task<List<ResultFixtureDto>> GetUpcomingFixturesAsync()
        {
            var value=await _fixtureDal.GetUpcomingFixturesAsync();
            return _mapper.Map<List<ResultFixtureDto>>(value);
        }

        public Task InsertFixtureAsync(CreateFixtureDto dto)
        {
            var value = _mapper.Map<Fixture>(dto);
            return _fixtureDal.InsertAsync(value);
        }
        public async Task UpdateFixtureAsync(UpdateFixtureDto dto)
        {
            var value = _mapper.Map<Fixture>(dto);
            await _fixtureDal.UpdateAsync(value);
        }
    }
}
