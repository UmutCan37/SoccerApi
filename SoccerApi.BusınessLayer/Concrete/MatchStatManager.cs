using AutoMapper;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.MatchStatDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Concrete
{
    public class MatchStatManager : IMatchStatService
    {
        private readonly IMatchStatDal _matchStatDal;
        private readonly IMapper _mapper;

        public MatchStatManager(IMatchStatDal matchStatDal, IMapper mapper)
        {
            _matchStatDal = matchStatDal;
            _mapper = mapper;
        }

        public async Task<List<ResultMatchStatDto>> GetAllMatchStatAsync()
        {
            var matchStats = await _matchStatDal.GetAllAsync();
            return _mapper.Map<List<ResultMatchStatDto>>(matchStats);
        }

        public async Task<GetByIdMatchStatDto> GetByIdMatchStatAsync(int id)
        {
            var matchStat = await _matchStatDal.GetByIdAsync(id);
            return _mapper.Map<GetByIdMatchStatDto>(matchStat);
        }

        public async Task InsertMatchStatAsync(CreateMatchStatDto dto)
        {
            var matchStat = _mapper.Map<MatchStat>(dto);
            await _matchStatDal.InsertAsync(matchStat);
        }

        public async Task UpdateMatchStatAsync(UpdateMatchStatDto dto)
        {
            var matchStat = _mapper.Map<MatchStat>(dto);
            await _matchStatDal.UpdateAsync(matchStat);
        }

        public async Task DeleteMatchStatAsync(int id)
        {
            await _matchStatDal.DeleteAsync(id);
        }

        public async Task<List<ResultMatchStatDto>> GetMatchStatsWithDetailsAsync()
        {
            var value =await _matchStatDal.GetMatchStatsWithDetailsAsync();
            return _mapper.Map<List<ResultMatchStatDto>>(value);
        }
    }
}
