namespace HealthcareSystem.Data.Middleware;
public class RequestIdHeaderMiddleware(RequestDelegate next,ILogger<RequestIdHeaderMiddleware> logger)
{
 public async Task InvokeAsync(HttpContext context){context.Response.Headers["X-Request-Id"]=context.TraceIdentifier;logger.LogInformation("Request {Id} {Method} {Path}",context.TraceIdentifier,context.Request.Method,context.Request.Path);await next(context);}
}
