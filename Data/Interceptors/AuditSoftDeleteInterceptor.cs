using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using HealthcareSystem.Models;
namespace HealthcareSystem.Data.Interceptors;
public sealed class AuditSoftDeleteInterceptor:SaveChangesInterceptor
{
 private static void Apply(DbContext? context)
 {
  if(context is null) return;
  var now=DateTime.UtcNow;
  foreach(var e in context.ChangeTracker.Entries<BaseEntity>())
  {
   if(e.State==EntityState.Added) e.Entity.CreateAt=now;
   if(e.State==EntityState.Modified) e.Entity.ModifiedAt=now;
   if(e.State==EntityState.Deleted)
   { e.State=EntityState.Modified; e.Entity.IsDeleted=true; e.Entity.ModifiedAt=now; }
  }
 }
 public override InterceptionResult<int> SavingChanges(DbContextEventData eventData,InterceptionResult<int> result)
 { Apply(eventData.Context); return base.SavingChanges(eventData,result); }
 public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,InterceptionResult<int> result,CancellationToken cancellationToken=default)
 { Apply(eventData.Context); return base.SavingChangesAsync(eventData,result,cancellationToken); }
}
