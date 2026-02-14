using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;
using TP1_2_3_4.Models;

namespace TP1_2_3_4.Interceptors
{
    public class AuditInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            if (eventData.Context is null) return result;

            UpdateTimestamps(eventData.Context);
            CreateAuditLogs(eventData.Context);

            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null) return new ValueTask<InterceptionResult<int>>(result);

            UpdateTimestamps(eventData.Context);
            CreateAuditLogs(eventData.Context);

            return new ValueTask<InterceptionResult<int>>(result);
        }

        private void UpdateTimestamps(DbContext context)
        {
            var entries = context.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    if (entry.Property("CreatedAt") != null)
                    {
                        entry.Property("CreatedAt").CurrentValue = DateTime.Now;
                    }
                }

                if (entry.State == EntityState.Modified)
                {
                    if (entry.Property("UpdatedAt") != null)
                    {
                        entry.Property("UpdatedAt").CurrentValue = DateTime.Now;
                    }
                }
            }
        }

        private void CreateAuditLogs(DbContext context)
        {
            var auditableEntities = context.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added ||
                           e.State == EntityState.Modified ||
                           e.State == EntityState.Deleted)
                .Where(e => e.Entity.GetType() != typeof(AuditLog));

            foreach (var entry in auditableEntities)
            {
                var entityName = entry.Entity.GetType().Name;
                var entityId = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id")?.CurrentValue;

                if (entityId == null) continue;

                var auditLog = new AuditLog
                {
                    EntityName = entityName,
                    EntityId = Convert.ToInt32(entityId),
                    Action = entry.State.ToString(),
                    Timestamp = DateTime.Now
                };

                if (entry.State == EntityState.Modified)
                {
                    var oldValues = new Dictionary<string, object?>();
                    var newValues = new Dictionary<string, object?>();

                    foreach (var property in entry.Properties)
                    {
                        if (property.IsModified)
                        {
                            oldValues[property.Metadata.Name] = property.OriginalValue;
                            newValues[property.Metadata.Name] = property.CurrentValue;
                        }
                    }

                    auditLog.OldValues = JsonSerializer.Serialize(oldValues);
                    auditLog.NewValues = JsonSerializer.Serialize(newValues);
                }
                else if (entry.State == EntityState.Added)
                {
                    var values = new Dictionary<string, object?>();
                    foreach (var property in entry.Properties)
                    {
                        values[property.Metadata.Name] = property.CurrentValue;
                    }
                    auditLog.NewValues = JsonSerializer.Serialize(values);
                }
                else if (entry.State == EntityState.Deleted)
                {
                    var values = new Dictionary<string, object?>();
                    foreach (var property in entry.Properties)
                    {
                        values[property.Metadata.Name] = property.CurrentValue;
                    }
                    auditLog.OldValues = JsonSerializer.Serialize(values);
                }

                context.Set<AuditLog>().Add(auditLog);
            }
        }
    }
}
