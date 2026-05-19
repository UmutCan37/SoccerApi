using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.EntityLayer.Entities
{
    public class MatchEvent
    {
        public int MatchEventId { get; set; }
        public int FixtureId { get; set; }
        public int PlayerId { get; set; }
        public int Minute { get; set; }
        public EventType EventType { get; set; }

        public Fixture Fixture { get; set; }
        public Player Player { get; set; }
    }
}
