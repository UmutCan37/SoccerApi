using SoccerApi.DtoLayer.Dtos.StandingsDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface IStandingsService
    {
        Task<List<StandingsDto>> GetStandingsAsync();
    }
}
