using AutoMapper;
using HealthcareSystem.Dtos;
using HealthcareSystem.Models;
using HealthcareSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace HealthcareSystem.Controllers;
[ApiController][Authorize][Route("api/[controller]")]
public class DoctorsController(IGenericRepository<Doctor> repo,IMapper mapper):ControllerBase
{
 [HttpGet] public async Task<IActionResult> GetAll()=>Ok(mapper.Map<IEnumerable<GetDoctorResponse>>(await repo.GetAllAsync()));
 [HttpGet("{id:int}")] public async Task<IActionResult> GetById(int id){var x=await repo.GetByIdAsync(id);return x is null?NotFound():Ok(mapper.Map<GetDoctorResponse>(x));}
 [HttpPost] public async Task<IActionResult> Create(CreateDoctorRequest dto){var x=await repo.CreateAsync(mapper.Map<Doctor>(dto));return CreatedAtAction(nameof(GetById),new{id=x.Id},mapper.Map<GetDoctorResponse>(x));}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,UpdateDoctorRequest dto){var x=await repo.GetByIdAsync(id);if(x is null)return NotFound();x.Name=dto.Name;x.Specialization=dto.Specialization;return await repo.UpdateAsync(x)?NoContent():NotFound();}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id)=>await repo.DeleteAsync(id)?NoContent():NotFound();
}
