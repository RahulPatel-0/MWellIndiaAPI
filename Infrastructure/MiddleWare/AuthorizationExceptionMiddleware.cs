using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.MiddleWare
{
    public class AuthorizationExceptionMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        public AuthorizationExceptionMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _requestDelegate(context);
            if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
            {
                context.Response.ContentType= "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    status = 400,
                    error = "Unauthorized",
                    message = "Action token is missing or invalid."
                }));
            }
            else if(context.Response.StatusCode == StatusCodes.Status403Forbidden)
            {
                context.Response.ContentType= "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    status = 403,
                    error = "Forbidden",
                    message = "You don not have permission to acccess this resource."
                }));

            }
        }
    }

    public static class AuthorizationExceptionMiddlewareExtension
    {
        public static IApplicationBuilder UseAuthorizationExceptionMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthorizationExceptionMiddleware>();
        }
    }
}
