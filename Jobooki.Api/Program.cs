using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Jobooki.Api.Configs;
using Jobooki.Api.Filters;
using Jobooki.Api.Middlewares;
using Jobooki.Application.Interfaces;
using Jobooki.Application.Services;
using Jobooki.Domain.Constants;
using Jobooki.Domain.Entities;
using Jobooki.Domain.Settings;
using Jobooki.Infrastructure.Security;
using Jobooki.Infrastructure.Services;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.Interfaces;
using Jobooki.Persistence.Repositories;
using Jobooki.Persistence.Seed;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;



var builder = WebApplication.CreateBuilder(args);

// =========================
// Swagger
// =========================

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Token. Example: Bearer eyJhbGciOiJIUzI1NiIs..."
    });

    options.AddSecurityRequirement(doc => new OpenApiSecurityRequirement 
        { [new OpenApiSecuritySchemeReference("Bearer", doc)] = [] }); });

// =========================
// Controllers
// =========================

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ApiResponseFilter>();
    })
    .AddApplicationPart(typeof(Program).Assembly);

// =========================
// Database
// =========================

var sqlConnectionString =
    builder.Configuration.GetConnectionString("SqlServerDB");

builder.Services.AddDbContext<JobookiDbContext>(options =>
{
    options.UseSqlServer(sqlConnectionString);
});

// =========================
// Identity
// =========================

builder.Services
    .AddIdentity<User, IdentityRole<Guid>>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireDigit = true;
        options.Password.RequireNonAlphanumeric = false;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<JobookiDbContext>()
    .AddDefaultTokenProviders();

// =========================
// JWT
// =========================

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

var jwt = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtSettings>()!;

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt.Secret)),

            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,

            ValidateAudience = true,
            ValidAudience = jwt.Audience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                Console.WriteLine($"Authorization: {context.Request.Headers.Authorization}");
                return Task.CompletedTask;
            },

            OnTokenValidated = context =>
            {
                Console.WriteLine("✅ Token Validated");
                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                Console.WriteLine("❌ Authentication Failed");
                Console.WriteLine(context.Exception.ToString());
                return Task.CompletedTask;
            },

            OnChallenge = context =>
            {
                Console.WriteLine("⚠️ Challenge");
                Console.WriteLine($"Error: {context.Error}");
                Console.WriteLine($"Description: {context.ErrorDescription}");
                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AppPolicies.ApprovedEmployer,
        policy =>
        {
            policy.RequireClaim(
                AppClaims.IsApproved,
                "True");
        });
});

// Dependency Injection
// =========================

builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<ICompanyService, CompanyService>();

builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IJobService, JobService>();

builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();

builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
builder.Services.AddScoped<IJobSeekerRepository, JobSeekerRepository>();
builder.Services.AddScoped<IResumeRepository, ResumeRepository>();
builder.Services.AddScoped<IJobSeekerService, JobSeekerService>();
builder.Services.AddScoped<IAttachmentRepository, AttachmentRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<ApiResponseFilter>();

builder.Services.AddTransient<GlobalExceptionHandlerMiddleware>();
builder.Services.AddTransient<LoggingMiddleware>();

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("Email"));



var app = builder.Build();

// =========================
// Pipeline
// =========================

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<JobookiDbContext>();
    await dbContext.Database.MigrateAsync();
    await DataSeeder.SeedAsync(dbContext);
}

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    string[] roles =
    {
        AppRoles.Admin,
        AppRoles.Employer,
        AppRoles.JobSeeker
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }
    }
}
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    var admin = await userManager.FindByEmailAsync("admin@jobooki.com");

    if (admin == null)
    {
        admin = new User(
            "Admin",
            "System",
            "admin@jobooki.com",
            "09123456789",
            DateOnly.Parse("2000-01-01"));

        admin.UserName = "admin";

        await userManager.CreateAsync(admin, "Admin123@");
        await userManager.AddToRoleAsync(admin, AppRoles.Admin);
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseMiddleware<LoggingMiddleware>();

app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
