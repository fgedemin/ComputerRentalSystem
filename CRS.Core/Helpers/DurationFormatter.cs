using System;

namespace CRS.Core.Helpers;

public static class DurationFormatter
{
    public const double HourlyRate = 25d;

    public static int GetElapsedMinutes(DateTime startTime, DateTime endTime)
    {
        return (int)(endTime.TruncatedMinute - startTime.TruncatedMinute).TotalMinutes;
    }

    public static string MinutesToDuration(int mins)
    {
        var (hrs, rem) = int.DivRem(mins, 60);

        return (hrs, rem) switch
        {
            (0, _) => $"{rem}m",
            (_, 0) => $"{hrs}h",
            _ => $"{hrs}h{rem}m"
        };
    }

    public static double CalculateRentalCost(DateTime startTime, DateTime endTime, double discount)
    {
        return (HourlyRate / 60d) * GetElapsedMinutes(startTime, endTime) * (1d - discount);
    }

    extension (DateTime dt)
    {
        public DateTime TruncatedMinute => dt.AddTicks(-(dt.Ticks % TimeSpan.TicksPerMinute));
    }
}