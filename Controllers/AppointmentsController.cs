using AutoMapper;
using HealthcareSystem.Data;
using HealthcareSystem.Dtos;
using HealthcareSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HealthcareSystem.Controllers;
[ApiController][Authorize][Route("api/[controller]")]
public class AppointmentsController(ApplicationContext db,IMapper mapper):ControllerBase
{
 [HttpGet] public async Task<IActionResult> GetAll()=>Ok(mapper.Map<IEnumerable<GetAppointmentResponse>>(await db.Appointments.Include(x=>x.Patient).Include(x=>x.Doctor).AsNoTracking().ToListAsync()));
 [HttpGet("{id:int}")] public async Task<IActionResult> GetById(int id){var x=await db.Appointments.Include(a=>a.Patient).Include(a=>a.Doctor).FirstOrDefaultAsync(a=>a.Id==id);return x is null?NotFound():Ok(mapper.Map<GetAppointmentResponse>(x));}
 [HttpPost] public async Task<IActionResult> Create(CreateAppointmentRequest dto)
 {
  if(!await db.Patients.AnyAsync(x=>x.Id==dto.PatientId)||!await db.Doctors.AnyAsync(x=>x.Id==dto.DoctorId))return BadRequest("PatientId and DoctorId must refer to existing records.");
  var x=mapper.Map<Appointment>(dto);db.Appointments.Add(x);await db.SaveChangesAsync();return CreatedAtAction(nameof(GetById),new{id=x.Id},mapper.Map<GetAppointmentResponse>(await db.Appointments.Include(a=>a.Patient).Include(a=>a.Doctor).FirstAsync(a=>a.Id==x.Id)));
 }
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,UpdateAppointmentRequest dto)
 {
  var x=await db.Appointments.FindAsync(id);if(x is null)return NotFound();
  if(!await db.Patients.AnyAsync(p=>p.Id==dto.PatientId)||!await db.Doctors.AnyAsync(d=>d.Id==dto.DoctorId))return BadRequest("PatientId and DoctorId must refer to existing records.");
  x.PatientId=dto.PatientId;x.DoctorId=dto.DoctorId;x.AppointmentDate=dto.AppointmentDate;await db.SaveChangesAsync();return NoContent();
 }
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){var x=await db.Appointments.FindAsync(id);if(x is null)return NotFound();db.Appointments.Remove(x);await db.SaveChangesAsync();return NoContent();}
}
