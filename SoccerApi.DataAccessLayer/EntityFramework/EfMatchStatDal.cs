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
    public class EfMatchStatDal : GenericRepository<MatchStat>, IMatchStatDal
    {
        private readonly SoccerApiContext _context;
        public EfMatchStatDal(SoccerApiContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<MatchStat>> GetMatchStatsWithDetailsAsync()
        {
            return await _context.MatchStats
                .Include(x => x.Fixture)
                .ThenInclude(f => f.HomeTeam)
                .Include(x => x.Fixture)
                .ThenInclude(f => f.AwayTeam)
                .ToListAsync();
        }
    }
}
