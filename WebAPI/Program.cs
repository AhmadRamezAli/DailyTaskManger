using Application;
using Application.Seeders;
using Domain;
using Domain.Abstractions;
using Domain.IRepositories;
using Domain.Utils;
using Infrastructure;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Presentation;
using Presentation.Authorizations;
using System.Configuration;
using System.Reflection;
using System.Text;
using WebAPI;
using WebAPI.MiddleWares;


var builder = WebApplication.CreateBuilder(args);

var applicationAssembly = typeof(Application.AssemblyReference).Assembly;

builder.Services.AddControllers();
builder.Services.AddApiService();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPresentation();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//// Register DbContext
builder.Services.AddDomain();
// Add services to the container.


builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));


// Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
var key = Encoding.ASCII.GetBytes(jwtSettings.Secret);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // for dev only
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthorization();
builder.Services.AddSingleton<ExceptionHandlerMiddleWare>();
var app = builder.Build();

// Configure the HTTP request pipeline. 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
var serviceProvider = app.Services;
app.UseMiddleware<ExceptionHandlerMiddleWare>();

await SeedingActivator.ActivateAndExecuteSeeders(serviceProvider, applicationAssembly);
app.Run();
