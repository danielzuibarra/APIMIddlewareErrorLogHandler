using APIMIddlewareErrorLogHandler.DTOs;
using APIMIddlewareErrorLogHandler.Middleware.ExceptionHandler;
using APIMIddlewareErrorLogHandler.Middleware.HttpRequest;
using APIMIddlewareErrorLogHandler.Middleware.TokenRequest;
using APIMIddlewareErrorLogHandler.Models;
using APIMIddlewareErrorLogHandler.Services.Authorization;
using APIMIddlewareErrorLogHandler.Services.ErrorHandler;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IErrorHandlerService, ErrorHandlerService>(); 
builder.Services.AddScoped<IAuthorizationService, AuthorizationService>(); 

builder.Services.AddScoped(typeof(TokenScopeDTO));
builder.Services.AddScoped(typeof(HttpRequestScopeDTO));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddDbContext<ErrorsHandlerDB>(options => options.UseInMemoryDatabase("ErrorsHandler"));

// add Windows authentication
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();

// add JWT authentication
var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(builder.Configuration.GetValue<string>("JwtSettings:Key")));
var SigningCredential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
builder.Services.AddAuthentication(config =>
{
    config.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(auth =>
{
    auth.RequireHttpsMetadata = false;
    auth.SaveToken = true;
    auth.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidateIssuer = false,
        ValidateAudience = false,
        ClockSkew = TimeSpan.Zero,
    };

    auth.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = contex => { if (contex.Exception.GetType() == typeof(SecurityTokenExpiredException)) { contex.Response.Headers.Add("Token-Expired", "true"); } return Task.CompletedTask; }
    };

});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Error Handler API",
        Description = "Improving error handler locally",
        Version = "v1"
    }); 
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer",

    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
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

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ErrorsHandlerDB>();
    db.Database.EnsureCreated();

    if (!db.User.Any())
    {
        db.User.Add(new User
        {
            IdUser = 1345,
            Name = "Daniel Zuniga",
            Enable = true,
            Created = DateTime.Now,
            UCreated = "system"
        });
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseHttpMiddleware();
app.UseTokenMiddleware();
app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandlerMiddleware();

app.MapControllers();

app.Run();
