using AutoMapper;
using HealthcareSystem.Data;
using HealthcareSystem.Dtos;
using HealthcareSystem.Models;
using HealthcareSystem.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HealthcareSystem.Controllers;
[ApiController][Authorize][Route("api/[controller]")]
public class PatientsController(ApplicationContext db,IPatientRepository patientRepo,IGenericRepository<Patient> repo,IMapper mapper):ControllerBase
{
 [HttpGet] public async Task<IActionResult> GetAll([FromQuery]int pageNumber=1,[FromQuery]int pageSize=10,[FromQuery]string? searchTerm=null)
 {var result=await patientRepo.GetAllAsync(pageNumber,pageSize,searchTerm);return Ok(result);}
 [HttpGet("{id:int}")] public async Task<IActionResult> GetById(int id)
 {var p=await repo.GetByIdAsync(id);return p is null?NotFound():Ok(mapper.Map<GetPatientResponse>(p));}
 [HttpPost] public async Task<IActionResult> Create(CreatePatientRequest dto)
 {var p=mapper.Map<Patient>(dto);await repo.CreateAsync(p);return CreatedAtAction(nameof(GetById),new{id=p.Id},mapper.Map<GetPatientResponse>(p));}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,UpdatePatientRequest dto)
 {var p=await repo.GetByIdAsync(id);if(p is null)return NotFound();p.Name=dto.Name;p.DateOfBirth=dto.DateOfBirth;await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id)=>await repo.DeleteAsync(id)?NoContent():NotFound();
}
