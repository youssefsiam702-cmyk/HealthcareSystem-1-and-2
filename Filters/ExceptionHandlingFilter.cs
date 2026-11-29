using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace HealthcareSystem.Filters;
public class ExceptionHandlingFilter(ILogger<ExceptionHandlingFilter> logger,IHostEnvironment env):IExceptionFilter
{
 public void OnException(ExceptionContext c)
 {
  logger.LogError(c.Exception,"Unhandled exception in {Action}, Trace {TraceId}",c.ActionDescriptor.DisplayName,c.HttpContext.TraceIdentifier);
  c.Result=new ObjectResult(new ProblemDetails{Status=500,Title="An unexpected error occurred.",Detail=env.IsDevelopment()?c.Exception.Message:"Please contact support.",Extensions={["traceId"]=c.HttpContext.TraceIdentifier}}){StatusCode=500};
  c.ExceptionHandled=true;
 }
}
