using SoccerApi.DtoLayer.Dtos.PlayerDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface IPlayerService
    {
        Task<List<ResultPlayerDto>> GetAllPlayerAsync();
        Task<GetByIdPlayerDto> GetByIdPlayerAsync(int id);
        Task InsertPlayerAsync(CreatePlayerDto dto);
        Task UpdatePlayerAsync(UpdatePlayerDto dto);
        Task DeletePlayerAsync(int id);

        Task<List<ResultPlayerDto>> GetPlayersWithDetailsAsync();
    }
}
