using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.EntityLayer.Entities
{
    public class Season
    {
        public int SeasonId { get; set; }

        public string Name { get; set; }

        public int Year { get; set; }

        public bool IsActive { get; set; }

        public List<Week> Weeks { get; set; }
    }
}
