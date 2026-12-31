using ClubAccounting.Domain.Interfaces;

namespace ClubAccounting.Domain.Base;

public abstract class AuditableEntity : BaseEntity, IAuditableCreatedAtEntity, IAuditableUpdatedAtEntity
{
    public DateTime CreatedAt { get; protected set; }

    public DateTime UpdatedAt { get; protected set; }
}
