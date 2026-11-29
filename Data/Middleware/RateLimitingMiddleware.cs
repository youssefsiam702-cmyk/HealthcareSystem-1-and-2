using System.Collections.Concurrent;
namespace HealthcareSystem.Data.Middleware;
public class RateLimitingMiddleware(RequestDelegate next)
{
 private static readonly ConcurrentDictionary<string,(DateTime Start,int Count)> Hits=new();
 public async Task InvokeAsync(HttpContext context)
 {
  var ip=context.Connection.RemoteIpAddress?.ToString()??"unknown";var now=DateTime.UtcNow;
  var state=Hits.AddOrUpdate(ip,(now,1),(_,old)=>now-old.Start>=TimeSpan.FromMinutes(1)?(now,1):(old.Start,old.Count+1));
  if(state.Count>60){context.Response.StatusCode=429;await context.Response.WriteAsJsonAsync(new{error="Rate limit exceeded. Try again shortly."});return;}
  await next(context);
 }
}
