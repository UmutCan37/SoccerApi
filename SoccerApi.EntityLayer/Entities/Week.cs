using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.EntityLayer.Entities
{
    public class Week
    {
        public int WeekId { get; set; }
        public int SeasonId { get; set; }
        public int WeekNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public Season Season { get; set; }
        public List<Fixture> Fixtures { get; set; }
    }
}
