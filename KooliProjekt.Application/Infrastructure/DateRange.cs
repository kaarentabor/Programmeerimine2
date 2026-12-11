using System;

namespace KooliProjekt.Application.Infrastructure;

internal static class DateRange
{
    internal static DateTime? EndExclusive(DateOnly? endDate)
    {
        // The last representable date has no following midnight.
        if (endDate == null || endDate == DateOnly.MaxValue)
        {
            return null;
        }

        return endDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
    }
}
