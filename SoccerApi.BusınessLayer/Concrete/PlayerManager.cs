using AutoMapper;
using SoccerApi.BusınessLayer.Abstract;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DtoLayer.Dtos.PlayerDto;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Concrete
{
    public class PlayerManager : IPlayerService
    {
        private readonly IPlayerDal _playerDal;
        private readonly IMapper _mapper;

        public PlayerManager(IMapper mapper, IPlayerDal playerDal)
        {
            _mapper = mapper;
            _playerDal = playerDal;
        }

        public async Task DeletePlayerAsync(int id)
        {
            await _playerDal.DeleteAsync(id);
        }

        public async Task<List<ResultPlayerDto>> GetAllPlayerAsync()
        {
            var values=await _playerDal.GetAllAsync();
            return _mapper.Map<List<ResultPlayerDto>>(values);
        }

        public async Task<GetByIdPlayerDto> GetByIdPlayerAsync(int id)
        {
            var values=await _playerDal.GetByIdAsync(id);
            return _mapper.Map<GetByIdPlayerDto>(values);
        }

        public async Task<List<ResultPlayerDto>> GetPlayersWithDetailsAsync()
        {
            var players=await _playerDal.GetPlayersWithDetailsAsync();
            return _mapper.Map<List<ResultPlayerDto>>(players);
        }

        public async Task InsertPlayerAsync(CreatePlayerDto dto)
        {
            var player = _mapper.Map<Player>(dto);
            await _playerDal.InsertAsync(player);
        }

        public async Task UpdatePlayerAsync(UpdatePlayerDto dto)
        {
            var player = _mapper.Map<Player>(dto);
            await _playerDal.UpdateAsync(player);
        }
    }
}
