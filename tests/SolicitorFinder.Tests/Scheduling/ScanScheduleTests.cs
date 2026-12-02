using SolicitorFinder.Core.Scheduling;

namespace SolicitorFinder.Tests.Scheduling;

public class ScanScheduleTests
{
    private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");
    private static readonly TimeOnly TwoAm = new(2, 0);

    private static DateTimeOffset Utc(int year, int month, int day, int hour, int minute = 0) =>
        new(year, month, day, hour, minute, 0, TimeSpan.Zero);

    [Fact]
    public void NextRun_BeforeTodaysRunTime_ReturnsToday()
    {
        var next = ScanSchedule.NextRun(Utc(2026, 12, 2, 1), TwoAm, London);

        Assert.Equal(Utc(2026, 12, 2, 2), next);
    }

    [Fact]
    public void NextRun_AfterTodaysRunTime_ReturnsTomorrow()
    {
        var next = ScanSchedule.NextRun(Utc(2026, 12, 2, 10), TwoAm, London);

        Assert.Equal(Utc(2026, 12, 3, 2), next);
    }

    [Fact]
    public void NextRun_ExactlyAtRunTime_ReturnsTomorrow()
    {
        var next = ScanSchedule.NextRun(Utc(2026, 12, 2, 2), TwoAm, London);

        Assert.Equal(Utc(2026, 12, 3, 2), next);
    }

    [Fact]
    public void NextRun_InBritishSummerTime_RunsAtTwoAmLocalNotTwoAmUtc()
    {
        var next = ScanSchedule.NextRun(Utc(2026, 7, 1, 12), TwoAm, London);

        Assert.Equal(Utc(2026, 7, 2, 1), next);
    }

    [Fact]
    public void NextRun_TimeSkippedWhenClocksGoForward_RunsAnHourLater()
    {
        // On 28 March 2027 UK clocks jump from 01:00 to 02:00, so 01:30 does not exist.
        var next = ScanSchedule.NextRun(Utc(2027, 3, 27, 12), new TimeOnly(1, 30), London);

        Assert.Equal(Utc(2027, 3, 28, 1, 30), next);
    }
}
