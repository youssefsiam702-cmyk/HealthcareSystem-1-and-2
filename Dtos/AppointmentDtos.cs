using System.ComponentModel.DataAnnotations;
namespace HealthcareSystem.Dtos;
public class CreateAppointmentRequest { [Range(1,int.MaxValue)] public int PatientId{get;set;} [Range(1,int.MaxValue)] public int DoctorId{get;set;} public DateTime AppointmentDate{get;set;} }
public class UpdateAppointmentRequest { [Range(1,int.MaxValue)] public int PatientId{get;set;} [Range(1,int.MaxValue)] public int DoctorId{get;set;} public DateTime AppointmentDate{get;set;} }
public class GetAppointmentResponse { public int Id{get;set;} public int PatientId{get;set;} public string? PatientName{get;set;} public int DoctorId{get;set;} public string? DoctorName{get;set;} public DateTime AppointmentDate{get;set;} }
