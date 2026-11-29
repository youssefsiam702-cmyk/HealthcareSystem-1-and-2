using System.ComponentModel.DataAnnotations;
namespace HealthcareSystem.Dtos;
public class UserRegisterRequest { [Required,EmailAddress] public string Email{get;set;}=""; [Required,MinLength(6)] public string Password{get;set;}=""; [Required] public string FullName{get;set;}=""; }
public class UserLoginRequest { [Required,EmailAddress] public string Email{get;set;}=""; [Required] public string Password{get;set;}=""; }
