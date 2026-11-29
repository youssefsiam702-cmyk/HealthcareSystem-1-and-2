using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
namespace HealthcareSystem.Filters;
public class ActionTimingFilter(ILogger<ActionTimingFilter> logger):IAsyncActionFilter
{
 public async Task OnActionExecutionAsync(ActionExecutingContext context,ActionExecutionDelegate next){var sw=Stopwatch.StartNew();try{await next();}finally{sw.Stop();logger.LogInformation("Action {Action} took {Elapsed} ms",context.ActionDescriptor.DisplayName,sw.Elapsed.TotalMilliseconds);}}
}
