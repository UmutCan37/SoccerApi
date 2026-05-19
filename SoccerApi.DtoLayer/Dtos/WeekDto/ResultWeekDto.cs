namespace SoccerApi.DtoLayer.Dtos.WeekDto
{
    public class ResultWeekDto
    {
        public int WeekId { get; set; }
        public int SeasonId { get; set; }

        public string SeasonName { get; set; }
        public int WeekNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
