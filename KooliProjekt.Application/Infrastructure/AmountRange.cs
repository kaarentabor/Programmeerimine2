using System;

namespace KooliProjekt.Application.Infrastructure;

internal static class AmountRange
{
    // Amount and TotalPrice are stored as decimal(18, 2).
    private const decimal MaximumStoredAmount = 9_999_999_999_999_999.99m;

    internal static decimal? InclusiveMinimum(decimal? amount)
    {
        return amount > -MaximumStoredAmount
            ? decimal.Round(amount.Value, 2, MidpointRounding.ToPositiveInfinity)
            : null;
    }

    internal static decimal? InclusiveMaximum(decimal? amount)
    {
        return amount < MaximumStoredAmount
            ? decimal.Round(amount.Value, 2, MidpointRounding.ToNegativeInfinity)
            : null;
    }

    internal static bool IsEmpty(decimal? minimum, decimal? maximum)
    {
        return minimum > MaximumStoredAmount || maximum < -MaximumStoredAmount || minimum > maximum;
    }
}
