using System.ComponentModel.DataAnnotations;
namespace HealthcareSystem.Models;
public class Doctor:BaseEntity
{
 [Required,MaxLength(150)] public string Name {get;set;}="";
 [Required,MaxLength(120)] public string Specialization {get;set;}="";
 public ICollection<Appointment> Appointments {get;set;}=new List<Appointment>();
}
