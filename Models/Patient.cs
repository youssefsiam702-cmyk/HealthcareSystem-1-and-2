using System.ComponentModel.DataAnnotations;
namespace HealthcareSystem.Models;
public class Patient:BaseEntity
{
 [Required,MaxLength(150)] public string Name {get;set;}="";
 public DateTime DateOfBirth {get;set;}
 public ICollection<Appointment> Appointments {get;set;}=new List<Appointment>();
}
