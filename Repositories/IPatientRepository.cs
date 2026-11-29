using HealthcareSystem.Models;
using HealthcareSystem.Results;
namespace HealthcareSystem.Repositories;
public interface IPatientRepository
{
 Task<PaginatedList<Patient>> GetAllAsync(int pageNumber,int pageSize,string? searchTerm);
}
