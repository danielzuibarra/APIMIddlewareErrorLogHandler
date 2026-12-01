using APIMIddlewareErrorLogHandler.DTOs;
using APIMIddlewareErrorLogHandler.Middleware.ExceptionHandler;
using APIMIddlewareErrorLogHandler.Middleware.TokenRequest;
using APIMIddlewareErrorLogHandler.Models;
using APIMIddlewareErrorLogHandler.Services.ErrorHandler;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IErrorHandlerService, ErrorHandlerService>(); 

builder.Services.AddScoped(typeof(TokenScopeDTO));
builder.Services.AddScoped(typeof(HttpRequestScopeDTO));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddDbContext<ErrorsHandlerDB>(options => options.UseInMemoryDatabase("ErrorsHandler"));
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Error Handler API",
        Description = "Improving error handler locally",
        Version = "v1"
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ErrorHandler API V1");
    });
}

app.UseHttpsRedirection();
app.UseTokenMiddleware();
app.UseAuthorization();
app.UseExceptionHandlerMiddleware();

app.MapControllers();

app.Run();
