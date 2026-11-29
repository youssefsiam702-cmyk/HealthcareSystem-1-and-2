using Microsoft.AspNetCore.Mvc.Filters;
namespace HealthcareSystem.Filters;
public class ActionExecutionLoggingFilter(ILogger<ActionExecutionLoggingFilter> logger):IActionFilter
{
 public void OnActionExecuting(ActionExecutingContext c)=>logger.LogInformation("Starting action {Action}",c.ActionDescriptor.DisplayName);
 public void OnActionExecuted(ActionExecutedContext c)=>logger.LogInformation("Finished action {Action}",c.ActionDescriptor.DisplayName);
}
