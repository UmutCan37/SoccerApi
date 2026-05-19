using Microsoft.EntityFrameworkCore;
using SoccerApi.DataAccessLayer.Abstract;
using SoccerApi.DataAccessLayer.Concrete;
using SoccerApi.DataAccessLayer.Repository;
using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.DataAccessLayer.EntityFramework
{
    public class EfFixtureDal : GenericRepository<Fixture>, IFixtureDal
    {
        private readonly SoccerApiContext _context;
        public EfFixtureDal(SoccerApiContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Fixture> GetFixtureByIdWithDetailsAsync(int id)
        {
            return await _context.Fixtures
                                .Include(f => f.HomeTeam)
                                .Include(f => f.AwayTeam)
                                .Include(f => f.Week)
                                .Include(f => f.MatchEvents)
                                    .ThenInclude(me => me.Player)
                                .Include(f => f.MatchStat)
                                .FirstOrDefaultAsync(f => f.FixtureId == id);
        }

        public async Task<List<Fixture>> GetFixturesByWeekAsync(int weekId)
        {
            return await _context.Fixtures
                    .Include(f => f.HomeTeam)
                    .Include(f => f.AwayTeam)
                    .Include(f => f.Week)
                    .Where(f => f.WeekId == weekId)
                    .ToListAsync();
        }

        public async Task<List<Fixture>> GetFixturesWithDetailsAsync()
        {
            return await _context.Fixtures
                .Include(f => f.HomeTeam)
                .Include(f => f.AwayTeam)
                .Include(f => f.Week)
                .Include(f => f.MatchEvents)
                .Include(f => f.MatchStat)
                .ToListAsync();
        }

        public async Task<List<Fixture>> GetLast5FixturesByTeamAsync(int teamId)
        {
            return await _context.Fixtures
                            .Include(f => f.HomeTeam)
                            .Include(f => f.AwayTeam)
                            .Where(f => (f.HomeTeamId == teamId || f.AwayTeamId == teamId)
                                     && f.Status == MatchStatus.Completed)
                            .OrderByDescending(f => f.MatchDate)
                            .Take(5)
                            .ToListAsync();
        }

        public async Task<List<Fixture>> GetUpcomingFixturesAsync()
        {
            return await _context.Fixtures
                            .Include(f => f.HomeTeam)
                            .Include(f => f.AwayTeam)
                            .Include(f => f.Week)
                            .Where(f => f.Status == MatchStatus.NotStarted)
                            .OrderBy(f => f.MatchDate)
                            .ToListAsync();
        }
    }
}
