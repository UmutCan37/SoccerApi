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
    public class EfWeekDal : GenericRepository<Week>, IWeekDal
    {
        private readonly SoccerApiContext _context;
        public EfWeekDal(SoccerApiContext context) : base(context)
        {
            _context = context;
        }
        public async Task<List<Week>> GetWeeksWithDetailsAsync()
        {
            return await _context.Weeks
                .Include(w => w.Season)
                .ToListAsync();
        }
    }
}
