namespace SoccerApi.DtoLayer.Dtos.TeamDto
{
    public class UpdateTeamDto
    {
        public int TeamId { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string LogoUrl { get; set; }
        public string StadiumName { get; set; }
        public string City { get; set; }
        public int Founded { get; set; }
    }
}
