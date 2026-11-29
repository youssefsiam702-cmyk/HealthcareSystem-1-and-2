using HealthcareSystem.Data;
using HealthcareSystem.Models;
using HealthcareSystem.Results;
using Microsoft.EntityFrameworkCore;
namespace HealthcareSystem.Repositories;
public class PatientRepository(ApplicationContext db):IPatientRepository
{
 public async Task<PaginatedList<Patient>> GetAllAsync(int pageNumber,int pageSize,string? searchTerm)
 {
  pageNumber=Math.Max(1,pageNumber);pageSize=Math.Clamp(pageSize,1,50);
  var q=db.Patients.AsNoTracking();
  if(!string.IsNullOrWhiteSpace(searchTerm))q=q.Where(p=>p.Name.Contains(searchTerm));
  var total=await q.CountAsync();var data=await q.OrderBy(p=>p.Id).Skip((pageNumber-1)*pageSize).Take(pageSize).ToListAsync();
  return new(){PageNumber=pageNumber,PageSize=pageSize,TotalRecords=total,Data=data};
 }
}
