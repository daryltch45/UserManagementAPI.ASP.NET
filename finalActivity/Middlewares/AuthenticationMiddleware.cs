using System.Net;
using Microsoft.AspNetCore.Http; 

class AuthenticationMiddleware
{
    RequestDelegate _next; 

    public AuthenticationMiddleware(RequestDelegate next)
    {
        this._next = next; 
    }

    public async Task InvokeAsync(Microsoft.AspNetCore.Http.HttpContext ctx)
    {
        //Check Token
        // Valid ? => Passt !
        // Not valid => unauthorized
        var authHeader = ctx.Request.Headers["Authorization"].ToString();

        if(!string.IsNullOrEmpty(authHeader))
        {
            // Valid User - token exists, proceed to next middleware
            await this._next(ctx);
        }
        else
        {
            // No token - return 401 Unauthorized
            ctx.Response.StatusCode = 401;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsync("{\"error\": \"Unauthorized\"}");
        }
    }


}