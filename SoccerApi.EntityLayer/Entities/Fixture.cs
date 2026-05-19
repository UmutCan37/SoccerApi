using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.EntityLayer.Entities
{
    public class Fixture
    {
        public int FixtureId { get; set; }
        public int WeekId { get; set; }
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
        public int? HomeScoreHT { get; set; }
        public int? AwayScoreHT { get; set; }
        public int? HomeScoreFT { get; set; }
        public int? AwayScoreFT { get; set; }
        public string StadiumName { get; set; }
        public DateTime MatchDate { get; set; }
        public string ImageUrl { get; set; }
        public MatchStatus Status { get; set; }

        public Week Week { get; set; }
        public Team HomeTeam { get; set; }
        public Team AwayTeam { get; set; }
        public List<MatchEvent> MatchEvents { get; set; }
        public MatchStat MatchStat { get; set; }
    }
}
