using System.Text;
using AutoMapper;
using HealthcareSystem.Data;
using HealthcareSystem.Data.Interceptors;
using HealthcareSystem.Data.Middleware;
using HealthcareSystem.Filters;
using HealthcareSystem.Models;
using HealthcareSystem.Repositories;
using HealthcareSystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers(o=>{o.Filters.Add<ActionExecutionLoggingFilter>();o.Filters.Add<ActionTimingFilter>();o.Filters.Add<ExceptionHandlingFilter>();});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{
 o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Name="Authorization",Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT",In=ParameterLocation.Header});
 o.AddSecurityRequirement(new OpenApiSecurityRequirement{{new OpenApiSecurityScheme{Reference=new OpenApiReference{Type=ReferenceType.SecurityScheme,Id="Bearer"}},Array.Empty<string>()}});
});
builder.Services.AddSingleton<AuditSoftDeleteInterceptor>();
builder.Services.AddDbContext<ApplicationContext>((sp,o)=>o.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")).AddInterceptors(sp.GetRequiredService<AuditSoftDeleteInterceptor>()));
builder.Services.AddIdentity<ApplicationUser,IdentityRole>().AddEntityFrameworkStores<ApplicationContext>().AddDefaultTokenProviders();
var key=Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer=builder.Configuration["Jwt:Issuer"],ValidAudience=builder.Configuration["Jwt:Audience"],IssuerSigningKey=new SymmetricSecurityKey(key)});
builder.Services.AddAuthorization();
builder.Services.AddAutoMapper(cfg=>{},typeof(Program));
builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
builder.Services.AddScoped<IPatientRepository,PatientRepository>();
builder.Services.AddScoped<JwtService>();
var app=builder.Build();
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<ApplicationContext>();await db.Database.EnsureCreatedAsync();}
app.UseMiddleware<RequestTimingMiddleware>();app.UseMiddleware<RequestIdHeaderMiddleware>();app.UseMiddleware<RateLimitingMiddleware>();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.UseHttpsRedirection();app.UseAuthentication();app.UseAuthorization();app.MapGet("/",()=>Results.Redirect("/swagger"));app.MapControllers();app.Run();
