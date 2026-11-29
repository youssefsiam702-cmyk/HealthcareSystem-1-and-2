using System.ComponentModel.DataAnnotations;
namespace HealthcareSystem.Dtos;
public class CreateDoctorRequest { [Required] public string Name{get;set;}=""; [Required] public string Specialization{get;set;}=""; }
public class UpdateDoctorRequest { [Required] public string Name{get;set;}=""; [Required] public string Specialization{get;set;}=""; }
public class GetDoctorResponse { public int Id{get;set;} public string Name{get;set;}=""; public string Specialization{get;set;}=""; }
