using AutoMapper;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.SeasonDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Concrete
{
    public class SeasonManager : ISeasonService
    {
        private readonly ISeasonDal _seasonDal;
        private readonly IMapper _mapper;

        public SeasonManager(IMapper mapper, ISeasonDal seasonDal)
        {
            _mapper = mapper;
            _seasonDal = seasonDal;
        }

        public async Task DeleteSeasonAsync(int id)
        {
            await _seasonDal.DeleteAsync(id);
        }

        public async Task<List<ResultSeasonDto>> GetAllSeasonAsync()
        {
            var values = await _seasonDal.GetAllAsync();
            return _mapper.Map<List<ResultSeasonDto>>(values);
        }

        public async Task<GetByIdSeasonDto> GetByIdSeasonAsync(int id)
        {
            var value=await _seasonDal.GetByIdAsync(id);
            return _mapper.Map<GetByIdSeasonDto>(value);
        }

        public async Task InsertSeasonAsync(CreateSeasonDto dto)
        {
            var value = _mapper.Map<Season>(dto);
            await _seasonDal.InsertAsync(value);
        }

        public async Task UpdateSeasonAsync(UpdateSeasonDto dto)
        {
            var value = _mapper.Map<Season>(dto);
            await _seasonDal.UpdateAsync(value);
        }
    }
}
