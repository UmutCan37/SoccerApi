namespace SoccerApi.DtoLayer.Dtos.TeamDto
{
    public class CreateTeamDto
    {
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string LogoUrl { get; set; }
        public string StadiumName { get; set; }
        public string City { get; set; }
        public int Founded { get; set; }
    }
}
