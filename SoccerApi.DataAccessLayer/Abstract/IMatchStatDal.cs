using SoccerApi.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.DataAccessLayer.Abstract
{
    public interface IMatchStatDal : IGenericDal<MatchStat>
    {
        Task<List<MatchStat>> GetMatchStatsWithDetailsAsync();
    }
}
