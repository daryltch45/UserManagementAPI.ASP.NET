using System.Net;
using Microsoft.AspNetCore.Http; 
class ExceptionMiddleware
{
    RequestDelegate _next; 

    public ExceptionMiddleware(RequestDelegate next)
    {
        this._next = next; 
    }

    public async Task InvokeAsync(Microsoft.AspNetCore.Http.HttpContext ctx)
    {
        try
        {
            await this._next(ctx);
        }
        catch(Exception ex)
        {
            ctx.Response.ContentType = "application/json";
            ctx.Response.StatusCode = 500;
            await ctx.Response.WriteAsync("{\"error\": \"Internal server error.\"}");
        }

    }


}