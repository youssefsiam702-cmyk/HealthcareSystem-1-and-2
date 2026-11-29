using HealthcareSystem.Data;
using HealthcareSystem.Models;
using Microsoft.EntityFrameworkCore;
namespace HealthcareSystem.Repositories;
public class GenericRepository<T>(ApplicationContext db):IGenericRepository<T> where T:BaseEntity
{
 public async Task<IEnumerable<T>> GetAllAsync()=>await db.Set<T>().AsNoTracking().ToListAsync();
 public Task<T?> GetByIdAsync(int id)=>db.Set<T>().FirstOrDefaultAsync(x=>x.Id==id);
 public async Task<T> CreateAsync(T entity){await db.Set<T>().AddAsync(entity);await db.SaveChangesAsync();return entity;}
 public async Task<bool> UpdateAsync(T entity){var old=await GetByIdAsync(entity.Id);if(old is null)return false;db.Entry(old).CurrentValues.SetValues(entity);await db.SaveChangesAsync();return true;}
 public async Task<bool> DeleteAsync(int id){var entity=await GetByIdAsync(id);if(entity is null)return false;db.Set<T>().Remove(entity);await db.SaveChangesAsync();return true;}
}
