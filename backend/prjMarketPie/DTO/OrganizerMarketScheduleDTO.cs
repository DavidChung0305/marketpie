namespace prjMarketPie.DTO
{
    public class OrganizerMarketScheduleDTO
    {
        public DateOnly ScheduleDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }
    }
}