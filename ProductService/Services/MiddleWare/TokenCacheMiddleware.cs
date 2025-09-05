using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text;

namespace ProductService.Services.MiddleWare
{
    public class TokenCacheMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IDistributedCache _cache;
        public TokenCacheMiddleware(RequestDelegate next, IDistributedCache cache)
        {
            _next = next;
            _cache = cache;
        }
        public async Task InvokeAsync(HttpContext context,IDistributedCache cache)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader != null && authHeader.StartsWith("Bearer "))
            {

               var token = authHeader.Replace("Bearer ", "");
                var exists = await _cache.GetAsync($"Token");
                if(exists == null)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Token expired or logged out.");
                    return;
                }
                var x = Encoding.UTF8.GetString(exists);
                if (x != token)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Token expired or logged out.");
                    return;
                }
            }            
            await _next(context);
        }
    }
}
