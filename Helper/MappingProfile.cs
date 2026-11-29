using AutoMapper;
using HealthcareSystem.Dtos;
using HealthcareSystem.Models;
namespace HealthcareSystem.Helper;
public class MappingProfile:Profile
{
 public MappingProfile()
 {
  CreateMap<Patient,GetPatientResponse>();
  CreateMap<CreatePatientRequest,Patient>();
  CreateMap<UpdatePatientRequest,Patient>();
  CreateMap<Doctor,GetDoctorResponse>();
  CreateMap<CreateDoctorRequest,Doctor>();
  CreateMap<UpdateDoctorRequest,Doctor>();
  CreateMap<Appointment,GetAppointmentResponse>()
   .ForMember(d=>d.PatientName,o=>o.MapFrom(s=>s.Patient!.Name))
   .ForMember(d=>d.DoctorName,o=>o.MapFrom(s=>s.Doctor!.Name));
  CreateMap<CreateAppointmentRequest,Appointment>();
  CreateMap<UpdateAppointmentRequest,Appointment>();
 }
}
