namespace SoccerApi.DtoLayer.Dtos.SeasonDto
{
    public class GetByIdSeasonDto
    {
        public int SeasonId { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public bool IsActive { get; set; }

    }
}
