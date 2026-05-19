using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoccerApi.EntityLayer.Entities
{
    public class Team
    {
        public int TeamId { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string LogoUrl { get; set; }
        public string StadiumName { get; set; }
        public string City { get; set; }
        public int Founded { get; set; }

        public List<Player> Players { get; set; }
        public List<Fixture> HomeFixtures { get; set; }
        public List<Fixture> AwayFixtures { get; set; }
    }
}
