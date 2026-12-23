using System.Text.Json.Serialization;
using Dayline.Api.EntityFramework;
using Dayline.Api.EntityFramework.Repositories;
using Dayline.Api.Exceptions;
using Dayline.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DbConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("ConnectionStrings:DbConnection is not set.");
}

builder.Services.AddDbContext<DaylineDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IUrineLogService, UrineLogService>();
builder.Services.AddScoped<IUrineLogRepository, UrineLogRepository>();
builder.Services.AddScoped<IStoolLogService, StoolLogService>();
builder.Services.AddScoped<IStoolLogRepository, StoolLogRepository>();
builder.Services.AddScoped<ITimelineService, TimelineService>();

var clerk = builder.Configuration.GetSection("Clerk");
var authorizedParties = clerk.GetSection("AuthorizedParties").Get<string[]>() ?? [];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.Authority = clerk["Authority"];
        o.MapInboundClaims = false;                            // keep "sub" as "sub"
        o.TokenValidationParameters.ValidateAudience = false;  // Clerk tokens have no "aud"
        o.TokenValidationParameters.NameClaimType = "sub";
        o.Events = new JwtBearerEvents
        {
            OnTokenValidated = ctx =>
            {
                // Native (Expo) tokens usually have no azp; web tokens must match an allowed origin.
                var azp = ctx.Principal?.FindFirst("azp")?.Value;
                if (azp is not null && !authorizedParties.Contains(azp))
                    ctx.Fail("Invalid authorized party.");
                return Task.CompletedTask;
            }
        };
    });

// Add FluentValidation validators from the assembly containing Program.cs
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins(authorizedParties).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();
}
else
{
    // Phones don't trust the dev HTTPS certificate, so only redirect outside Development.
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
