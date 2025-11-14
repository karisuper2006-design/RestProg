using System;

namespace RestMini.Domain.ValueObjects;

public sealed record DateRange(DateTimeOffset? From, DateTimeOffset? To)
{
    public static DateRange Create(DateTimeOffset? from, DateTimeOffset? to)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            throw new ArgumentException("The start date must be earlier than the end date.");
        }

        return new DateRange(from, to);
    }

    public bool HasStart => From.HasValue;
    public bool HasEnd => To.HasValue;
}
