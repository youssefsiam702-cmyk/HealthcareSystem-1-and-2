using System.Diagnostics;
namespace HealthcareSystem.Data.Middleware;
public class RequestTimingMiddleware(RequestDelegate next,ILogger<RequestTimingMiddleware> logger)
{
 public async Task InvokeAsync(HttpContext context){var sw=Stopwatch.StartNew();try{await next(context);}finally{sw.Stop();logger.LogInformation("{Method} {Path} completed in {Elapsed}ms",context.Request.Method,context.Request.Path,sw.Elapsed.TotalMilliseconds);}}
}
