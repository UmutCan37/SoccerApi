using SoccerApi.DtoLayer.Dtos.SeasonDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.BusınessLayer.Abstract
{
    public interface ISeasonService
    {
        Task<List<ResultSeasonDto>> GetAllSeasonAsync();
        Task<GetByIdSeasonDto> GetByIdSeasonAsync(int id);
        Task InsertSeasonAsync(CreateSeasonDto dto);
        Task UpdateSeasonAsync(UpdateSeasonDto dto);
        Task DeleteSeasonAsync(int id);
    }
}
