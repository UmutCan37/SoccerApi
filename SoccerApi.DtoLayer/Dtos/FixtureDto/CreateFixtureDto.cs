using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.DtoLayer.Dtos.FixtureDto
{
    public class CreateFixtureDto
    {
        public int WeekId { get; set; }
        public int HomeTeamId { get; set; }
        public int AwayTeamId { get; set; }
        public string StadiumName { get; set; }
        public DateTime MatchDate { get; set; }
        public string ImageUrl { get; set; }
        public MatchStatus Status { get; set; }
    }
}
