using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.DataAccessLayer.Abstract
{
    public interface IFixtureDal : IGenericDal<Fixture>
    {
        Task<List<Fixture>> GetFixturesWithDetailsAsync();

        Task<List<Fixture>> GetFixturesByWeekAsync(int weekId);
        Task<Fixture> GetFixtureByIdWithDetailsAsync(int id);
        Task<List<Fixture>> GetUpcomingFixturesAsync();
        Task<List<Fixture>> GetLast5FixturesByTeamAsync(int teamId);
    }
}
