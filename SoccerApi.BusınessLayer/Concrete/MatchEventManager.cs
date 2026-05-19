using AutoMapper;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.MatchEventDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Concrete
{
    public class MatchEventManager : IMatchEventService
    {
        private readonly IMatchEventDal _matchEventDal;
        private readonly IMapper _mapper;

        public MatchEventManager(IMatchEventDal matchEventDal, IMapper mapper)
        {
            _matchEventDal = matchEventDal;
            _mapper = mapper;
        }

        public async Task<List<ResultMatchEventDto>> GetAllMatchEventAsync()
        {
            var matchEvents = await _matchEventDal.GetAllAsync();
            return _mapper.Map<List<ResultMatchEventDto>>(matchEvents);
        }

        public async Task<GetByIdMatchEventDto> GetByIdMatchEventAsync(int id)
        {
            var matchEvent = await _matchEventDal.GetByIdAsync(id);
            return _mapper.Map<GetByIdMatchEventDto>(matchEvent);
        }

        public async Task InsertMatchEventAsync(CreateMatchEventDto dto)
        {
            var matchEvent = _mapper.Map<MatchEvent>(dto);
            await _matchEventDal.InsertAsync(matchEvent);
        }

        public async Task UpdateMatchEventAsync(UpdateMatchEventDto dto)
        {
            var matchEvent = _mapper.Map<MatchEvent>(dto);
            await _matchEventDal.UpdateAsync(matchEvent);
        }

        public async Task DeleteMatchEventAsync(int id)
        {
            await _matchEventDal.DeleteAsync(id);
        }

        public async Task<List<ResultMatchEventDto>> GetMatchEventsWithDetailsAsync()
        {
            var value = await _matchEventDal.GetMatchEventsWithDetailsAsync();
            return _mapper.Map<List<ResultMatchEventDto>>(value);
        }
    }
}
