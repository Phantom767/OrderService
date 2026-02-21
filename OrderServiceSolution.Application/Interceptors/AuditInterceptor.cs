using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace OrderServiceSolution.Application.Interceptors;

public class AuditInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {        
        ProcessEntities(eventData.Context);

        return base.SavingChanges(eventData, result);
    }
    
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ProcessEntities(eventData.Context);

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ProcessEntities(DbContext? context)
    {
        if (context == null) return;

        var entries = context.ChangeTracker.Entries<IAuditable>();
        var now = DateTime.UtcNow;
        
        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedOn = now; 
                    entry.Entity.UpdatedOn = now; 
                    entry.Entity.IsDeleted = false;
                    break;
                case EntityState.Modified: 
                    if (!entry.Entity.IsDeleted)
                        entry.Entity.UpdatedOn = now;
                    break;
                case EntityState.Deleted:
                    Delete(entry, now);
                    break;
            }
        }
    }

    private void Delete(EntityEntry<IAuditable> entry, DateTime now)
    {
        if (entry.Entity.IsDeleted)
        {
            entry.State = EntityState.Detached;
            return;
        }
        entry.State = EntityState.Modified;
        entry.Entity.IsDeleted = true;
        entry.Entity.UpdatedOn = now;
    }
}