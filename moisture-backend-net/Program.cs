using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Moisture.Backend.Api.Data;
using Moisture.Backend.Api.Repositories;
using Moisture.Backend.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers-kerros
builder
    .Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// CORS React-frontendille
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});

// Data: EF Core + PostgreSQL
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["DATABASE_URL"];

//var connectionString =
//   Environment.GetEnvironmentVariable("DATABASE_URL");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (!string.IsNullOrWhiteSpace(connectionString))
    {
        options.UseNpgsql(connectionString);
    }
});

// JWT-autentikointi
var jwtKey = builder.Configuration["JWT_SECRET"] ?? "dev-secret-change-me";
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        };
    });

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Plants API", Version = "v1" });
});

// Repositories-kerros
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IPlantsRepository, PlantsRepository>();
builder.Services.AddScoped<IDevicesRepository, DevicesRepository>();

// Services-kerros
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPlantsService, PlantsService>();
builder.Services.AddScoped<IDevicesService, DevicesService>();

var app = builder.Build();

// Swagger dev-ympäristössä (Scalar voi lukea OpenAPI JSON:n)
if (app.Environment.IsDevelopment())
{
    app.MapSwagger("/openapi/{documentName}.json");
    app.MapScalarApiReference(); // /scalar
}

app.UseRouting();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Health-check Node-backendin tapaan
/*
app.MapGet("/api/health", () => Results.Json(new
{
    status = "ok",
    ts = DateTime.UtcNow.ToString("O")
}));
*/
app.Run("http://0.0.0.0:8001");
