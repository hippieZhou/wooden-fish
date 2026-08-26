using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using WoodenFishApp.Core.DataAccess.Entities;
using WoodenFishApp.Core.Helpers;

namespace WoodenFishApp.Core.DataAccess.Interceptors;

/// <summary>
/// On insert, assigns <see cref="BaseEntry.Id"/> (when empty) and sets <see cref="BaseEntry.CreatedAt"/> in UTC.
/// </summary>
public sealed class AuditableEntityInterceptor : SaveChangesInterceptor
{
    public AuditableEntityInterceptor()
    {
    }

    public static void ApplyInsertDefaults(ChangeTracker changeTracker)
    {
        foreach (var entry in changeTracker.Entries<BaseEntry>())
        {
            if (entry.State != EntityState.Added)
            {
                continue;
            }

            if (entry.Entity.Id == Guid.Empty)
            {
                entry.Property(e => e.Id).CurrentValue = Guid.CreateVersion7();
            }

            entry.Property(e => e.CreatedAt).CurrentValue = TimeProvider.System.GetUtcNow();
        }
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
        {
            ApplyInsertDefaults(eventData.Context.ChangeTracker);
        }

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            ApplyInsertDefaults(eventData.Context.ChangeTracker);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
