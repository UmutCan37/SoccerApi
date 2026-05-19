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
    public class EfPlayerDal : GenericRepository<Player>, IPlayerDal
    {
        private readonly SoccerApiContext _context;
        public EfPlayerDal(SoccerApiContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Player>> GetPlayersWithDetailsAsync()
        {
            return await _context.Players.Include(p => p.Team).ToListAsync();
        }
    }
}
