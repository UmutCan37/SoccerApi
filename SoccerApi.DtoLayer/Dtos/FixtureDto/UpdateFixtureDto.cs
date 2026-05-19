using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.DtoLayer.Dtos.FixtureDto
{
    public class UpdateFixtureDto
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
    }
}
