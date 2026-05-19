using AutoMapper;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.WeekDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Concrete
{
    public class WeekManager : IWeekService
    {
        private readonly IWeekDal _weekDal;
        private readonly IMapper _mapper;

        public WeekManager(IMapper mapper, IWeekDal weekDal)
        {
            _mapper = mapper;
            _weekDal = weekDal;
        }

        public async Task DeleteWeekAsync(int id)
        {
            await _weekDal.DeleteAsync(id);
        }

        public async Task<List<ResultWeekDto>> GetAllWeekAsync()
        {
            var values=await _weekDal.GetAllAsync();
            return _mapper.Map<List<ResultWeekDto>>(values);
        }

        public async Task<GetByIdWeekDto> GetByIdWeekAsync(int id)
        {
            var values=await _weekDal.GetByIdAsync(id);
            return _mapper.Map<GetByIdWeekDto>(values);
        }

        public async Task<List<ResultWeekDto>> GetWeeksWithDetailsAsync()
        {
            var weeks = await _weekDal.GetWeeksWithDetailsAsync();
            return _mapper.Map<List<ResultWeekDto>>(weeks);
        }

        public async Task InsertWeekAsync(CreateWeekDto dto)
        {
            var values = _mapper.Map<Week>(dto);
            await _weekDal.InsertAsync(values);
        }

        public async Task UpdateWeekAsync(UpdateWeekDto dto)
        {
           var values = _mapper.Map<Week>(dto);
            await _weekDal.UpdateAsync(values);
        }
    }
}
