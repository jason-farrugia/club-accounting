namespace ClubAccounting.Api.Tests.Infrastructure;

internal sealed class OffsetTimeProvider(TimeSpan offset) : TimeProvider
{
    public override DateTimeOffset GetUtcNow()
    {
        return base.GetUtcNow() + offset;
    }
}
