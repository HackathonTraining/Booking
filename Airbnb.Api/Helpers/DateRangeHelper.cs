namespace Airbnb.Api.Helpers;

public static class DateRangeHelper
{
    public static int GetNights(DateOnly startDate, DateOnly endDate)
    {
        return endDate.DayNumber - startDate.DayNumber;
    }

    public static bool Overlaps(DateOnly firstStart, DateOnly firstEnd, DateOnly secondStart, DateOnly secondEnd)
    {
        return firstStart < secondEnd && secondStart < firstEnd;
    }
}
