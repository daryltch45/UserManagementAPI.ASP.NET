var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); 

var app = builder.Build();



app.UseMiddleware<ExceptionMiddleware>(); 
app.UseMiddleware<AuthenticationMiddleware>(); 
app.UseMiddleware<LoggingMiddleware>(); 


app.MapControllers(); 

app.MapGet("/", () => "Hello World!");

app.Run();
