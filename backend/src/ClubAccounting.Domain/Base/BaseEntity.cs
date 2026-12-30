namespace ClubAccounting.Domain.Base;

public abstract class BaseEntity
{
    public long Id { get; set; }

    public ulong RowVersion { get; set; }
}
