using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SmartEmailGeneratorApi.Infrastructure.Data;
using SmartEmailGeneratorApi.Infrastructure.Repositories;
using SmartEmailGeneratorApi.Infrastructure.Services;
using SmartEmailGeneratorApi.Application.Interfaces;
using SmartEmailGeneratorApi.Application.Services;
using SmartEmailGeneratorApi.Middleware;
using AspNetCoreRateLimit;
using SmartEmailGeneratorApi;

var builder = WebApplication.CreateBuilder(args);

// Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("logs/smartemail-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Smart Email Generator API", Version = "v1" });
});

// EF Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));

// Repositories
builder.Services.AddScoped<IEmailRepository, EmailRepository>();

// Application Services
builder.Services.AddScoped<IEmailCleaner, EmailCleaner>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Groq Service - Sole AI Provider
builder.Services.AddHttpClient<IAIService, GroqService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue<int>("GroqSettings:TimeoutSeconds"));
});
builder.Services.Configure<GroqSettings>(builder.Configuration.GetSection("GroqSettings"));

// Rate Limiting - IP based
builder.Services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("RateLimiting"));
builder.Services.AddMemoryCache();
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>(); 

// CORS for development
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Smart Email Generator API v1");
    });
}
else
{
    app.UseExceptionHandler("/error");
}

app.UseHttpsRedirection();

// Enable static files for UI
app.UseDefaultFiles();
app.UseStaticFiles();

// Rate Limiting middleware
app.UseIpRateLimiting();

app.UseCors();
app.UseSerilogRequestLogging();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapControllers();

// Automatically create database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred creating the DB on startup.");
    }
}

app.Run();
