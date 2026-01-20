using System.Net;
using Microsoft.AspNetCore.Http; 
class LoggingMiddleware
{
    RequestDelegate _next; 

    public LoggingMiddleware(RequestDelegate next)
    {
        this._next = next; 
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        
        await this._next(ctx); 

        Console.WriteLine(
            $"{DateTime.Now} - Method: {ctx.Request.Method} - Path: {ctx.Request.Path} - StatusCode: {ctx.Response.StatusCode}"
            ); 
    }


}