namespace SoccerApi.DtoLayer.Dtos.PlayerDto
{
    public class UpdatePlayerDto
    {
        public int PlayerId { get; set; }
        public int TeamId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public int ShirtNumber { get; set; }
    }
}
