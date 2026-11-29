using System.ComponentModel.DataAnnotations;
namespace HealthcareSystem.Dtos;
public class CreatePatientRequest { [Required] public string Name{get;set;}=""; public DateTime DateOfBirth{get;set;} }
public class UpdatePatientRequest { [Required] public string Name{get;set;}=""; public DateTime DateOfBirth{get;set;} }
public class GetPatientResponse { public int Id{get;set;} public string Name{get;set;}=""; public DateTime DateOfBirth{get;set;} }
