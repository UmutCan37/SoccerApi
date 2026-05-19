using static SoccerApi.EntityLayer.Entities.Enum;
namespace SoccerApi.DtoLayer.Dtos.MatchEventDto
{
    public class CreateMatchEventDto
    {
        public int FixtureId { get; set; }
        public int PlayerId { get; set; }
        public int Minute { get; set; }
        public EventType EventType { get; set; }
    }
}
