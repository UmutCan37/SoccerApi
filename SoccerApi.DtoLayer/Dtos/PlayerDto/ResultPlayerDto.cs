namespace SoccerApi.DtoLayer.Dtos.PlayerDto
{
    public class ResultPlayerDto
    {
        public int PlayerId { get; set; }
        public int TeamId { get; set; }

        public string TeamName { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public int ShirtNumber { get; set; }
    }
}
