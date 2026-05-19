

using static SoccerApi.EntityLayer.Entities.Enum;

namespace SoccerApi.DtoLayer.Dtos.MatchEventDto
{
    public class GetByIdMatchEventDto
    {
        public int MatchEventId { get; set; }
        public int FixtureId { get; set; }
        public string PlayerName { get; set; }
        public int Minute { get; set; }
        public EventType EventType { get; set; }
    }
}
