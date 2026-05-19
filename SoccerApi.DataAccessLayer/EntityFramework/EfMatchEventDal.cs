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

namespace SoccerApi.DataAccessLayer.EntityFramework
{
    public class EfMatchEventDal : GenericRepository<MatchEvent>, IMatchEventDal
    {
        private readonly SoccerApiContext _context;
        public EfMatchEventDal(SoccerApiContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<MatchEvent>> GetMatchEventsWithDetailsAsync()
        {
            return await _context.MatchEvents.Include(me => me.Fixture)
                    .ThenInclude(f => f.HomeTeam)
                .Include(me => me.Fixture)
                    .ThenInclude(f => f.AwayTeam)
                .Include(me => me.Player)
                .ToListAsync();
        }
    }
}
