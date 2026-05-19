

using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.DtoLayer.Dtos.FixtureDto
{
    public class ResultFixtureDto
    {
        public int FixtureId { get; set; }
        public int WeekId { get; set; }
        public string HomeTeamName { get; set; }
        public string HomeTeamLogo { get; set; }
        public string AwayTeamName { get; set; }
        public string AwayTeamLogo { get; set; }
        public int? HomeScoreHT { get; set; }
        public int? AwayScoreHT { get; set; }
        public int? HomeScoreFT { get; set; }
        public int? AwayScoreFT { get; set; }
        public string StadiumName { get; set; }
        public DateTime MatchDate { get; set; }
        public string ImageUrl { get; set; }
        public MatchStatus Status { get; set; }
    }
}
