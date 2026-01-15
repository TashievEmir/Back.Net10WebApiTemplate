using BackTemplate.Net10.Data;
using BackTemplate.Net10.Helpers;
using BackTemplate.Net10.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace BackTemplate.Net10.Authorization
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly AppSettings _appSettings;

        public JwtMiddleware(RequestDelegate next, IOptions<AppSettings> appSettings)
        {
            _next = next;
            _appSettings = appSettings.Value;
        }

        public async Task Invoke(HttpContext context, DataContext dataContext, IJwtUtils jwtUtils)
        {
            var user = context.User.Identity;
            var path = context.Request.Path.Value;
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var accountId = jwtUtils.ValidateJwtToken(token);
            if (!user.IsAuthenticated && !path.Contains("css") && !path.StartsWith("/assets") && !path.StartsWith("/Auth/Login") && path != "/api/v1/Accounts/authenticate" && path != "/api/v1/migrate" && path != "/api/v1/Accounts/refresh-token" && accountId == null)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                response.StatusCode = (int)StatusCodes.Status401Unauthorized;
                var result = JsonSerializer.Serialize(new { message = "Unauthorized" });
                await response.WriteAsync(result);
                return;
            }
            if (accountId != null || user.IsAuthenticated)
            {
                long userId = accountId != null ? accountId.Value : Convert.ToInt64(user.Name);
                // attach account to context on successful jwt validation
                var account = await dataContext.Accounts.Include(a => a.Roles).FirstOrDefaultAsync(b => b.Id == userId);
                context.Items["Account"] = account;
                var route = await dataContext.Routes.Include(a => a.Roles).FirstOrDefaultAsync(b => b.Path == path);
                if (route == null && path != "/api/v1/Routes/Create" && path != "/api/v1/Accounts/authenticate" && path != "/api/v1/Accounts/refresh-token" && path != "/api/v1/Accounts/revoke-token" && !path.StartsWith("/assets") && !path.StartsWith("/Auth/Login") && path != "/test")
                {
                    var response = context.Response;
                    response.ContentType = "application/json";
                    response.StatusCode = (int)StatusCodes.Status404NotFound;
                    var result = JsonSerializer.Serialize(new { message = "NotFound" });
                    await response.WriteAsync(result);
                    return;
                }
                if (route != null)
                {
                    var rr = route.Roles.Intersect(account.Roles);
                    if (!rr.Any() && !account.Roles.Select(s => s.Name).Contains("admin"))
                    {
                        var response = context.Response;
                        response.ContentType = "application/json";
                        response.StatusCode = (int)StatusCodes.Status403Forbidden;
                        var result = JsonSerializer.Serialize(new { message = "Forbidden" });
                        await response.WriteAsync(result);
                        return;
                    }
                }
            }
            await _next(context);
        }
    }
}
