using System;
using System.Collections.Generic;

namespace prjMarketPie.Models;

public partial class MarketSchedule
{
    public int MarketScheduleId { get; set; }

    public int MarketId { get; set; }

    public DateOnly ScheduleDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }
}
