namespace SolicitorFinder.Core.Scheduling;

public static class ScanSchedule
{
    public static DateTimeOffset NextRun(DateTimeOffset now, TimeOnly timeOfDay, TimeZoneInfo timeZone)
    {
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, timeZone).DateTime);

        var runToday = ToInstant(today, timeOfDay, timeZone);
        return runToday > now ? runToday : ToInstant(today.AddDays(1), timeOfDay, timeZone);
    }

    private static DateTimeOffset ToInstant(DateOnly date, TimeOnly timeOfDay, TimeZoneInfo timeZone)
    {
        var local = date.ToDateTime(timeOfDay);

        // When the clocks go forward, an hour is skipped and a time inside it never happens.
        if (timeZone.IsInvalidTime(local))
        {
            local = local.AddHours(1);
        }

        return new DateTimeOffset(local, timeZone.GetUtcOffset(local));
    }
}
