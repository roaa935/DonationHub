using DonationHub.Api.Common.Errors;
using DonationHub.Application;
using DonationHub.Application.Options;
using DonationHub.Infrastructure;
using DonationHub.Infrastructure.Identity.Seeding;
using DonationHub.Infrastructure.Seeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Error handling services
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 2. Application services
builder.Services.AddApplicationServices();

// 3. Infrastructure services
builder.Services.AddInfrastructureServices(builder.Configuration);

// 4. Controllers and API documentation
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 5. JWT configuration
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration("Jwt")
    .ValidateDataAnnotations()
    .ValidateOnStart();

var jwtSettings = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtOptions>()!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),

            ClockSkew = TimeSpan.Zero,

            NameClaimType = "UserId",
            RoleClaimType = ClaimTypes.Role
        };
    });

builder.Services.AddAuthorization();

// 6. Other options
builder.Services.AddOptions<SeedAdminOptions>()
    .BindConfiguration("SeedAdmin")
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<DonationOptions>()
    .BindConfiguration("Donation")
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Build application
var app = builder.Build();

// 7. Development tools
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 8. Middleware pipeline
app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// 9. Seed database
using (var scope = app.Services.CreateScope())
{
    var rolesSeeder = scope.ServiceProvider
        .GetRequiredService<RolesSeeder>();

    await rolesSeeder.SeedAsync();

    var adminSeeder = scope.ServiceProvider
        .GetRequiredService<AdminSeeder>();

    await adminSeeder.SeedAsync(cancellationToken: default);
}

// 10. Endpoints
app.MapControllers();

app.Run();