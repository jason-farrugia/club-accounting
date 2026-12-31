using ClubAccounting.Domain.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ClubAccounting.Api.Tests.Infrastructure;

/// <summary>SQLite cannot generate a row version, so give the column a default.</summary>
internal sealed class SqliteRowVersionModelCustomizer(ModelCustomizerDependencies dependencies)
    : ModelCustomizer(dependencies)
{
    public override void Customize(ModelBuilder modelBuilder, DbContext context)
    {
        base.Customize(modelBuilder, context);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            entityType.FindProperty(nameof(BaseEntity.RowVersion))?.SetDefaultValueSql("0");
        }
    }
}
