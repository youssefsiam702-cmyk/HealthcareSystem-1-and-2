using HealthcareSystem.Dtos;
using HealthcareSystem.Models;
using HealthcareSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace HealthcareSystem.Controllers;
[ApiController][Route("api/[controller]")]
public class AccountController(UserManager<ApplicationUser> users,SignInManager<ApplicationUser> signIn,JwtService jwt):ControllerBase
{
 [HttpPost("register")] public async Task<IActionResult> Register(UserRegisterRequest dto)
 {
  var user=new ApplicationUser{UserName=dto.Email,Email=dto.Email,FullName=dto.FullName};
  var result=await users.CreateAsync(user,dto.Password);
  return result.Succeeded?Created("",new{user.Id,user.Email,user.FullName}):BadRequest(result.Errors);
 }
 [HttpPost("login")] public async Task<IActionResult> Login(UserLoginRequest dto)
 {
  var user=await users.FindByEmailAsync(dto.Email);
  if(user is null||!(await signIn.CheckPasswordSignInAsync(user,dto.Password,false)).Succeeded)return Unauthorized("Invalid credentials.");
  return Ok(new{token=jwt.GenerateToken(user)});
 }
}
