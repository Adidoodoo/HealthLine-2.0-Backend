using System.Text;
using HealthLine;
using HealthLine.Services.AuthServices;
using HealthLine.Services;
using HealthLine.Services.AccountServices;
using HealthLine.Services.DepartmentServices;
using HealthLine.Services.HospitalServices;
using HealthLine.Services.PatientServices;
using HealthLine.Services.ScheduleServices;
using HealthLine.Services.StaffServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ConnString");
var jwtKey = builder.Configuration["JwtConfig:Key"];

builder.Services.AddDbContext<DatabaseContext>(options =>
    options
        .UseNpgsql(connectionString, npgsql =>
        {
            npgsql.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorCodesToAdd: null);
            npgsql.CommandTimeout(60);
        })
        .UseSnakeCaseNamingConvention());

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["JwtConfig:Issuer"],
            ValidAudience = builder.Configuration["JwtConfig:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimsGetter.EmailClaim,
            RoleClaimType = ClaimsGetter.RoleClaim
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = SessionValidator.OnTokenValidated
        };
    });

builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("WebFrontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders(SessionValidator.SessionRevokedHeader));
});

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "HealthLine API", Version = "v1" });

    const string schemeId = "Bearer";

    options.AddSecurityDefinition(schemeId, new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the accessToken from /api/auth/login (without the word Bearer)"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        { new OpenApiSecuritySchemeReference(schemeId, document), new List<string>() }
    });
});

builder.Services.AddScoped<JwtGenerationService>();
builder.Services.AddScoped<RegistrationService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<AccountProfileService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<StaffService>();
builder.Services.AddScoped<StaffScheduleService>();
builder.Services.AddScoped<PatientProfileService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<WalkInPatientService>();
builder.Services.AddScoped<HospitalService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("WebFrontend");

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
    {
    }
    catch (UnauthorizedAccessException ex)
    {
        if (context.Response.HasStarted) throw;

        if (context.Items.ContainsKey(SessionValidator.SessionRevokedKey))
            context.Response.Headers[SessionValidator.SessionRevokedHeader] = "true";

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Unauthorized",
            Detail = ex.Message
        });
    }
    catch (Exception ex)
    {
        if (context.Response.HasStarted) throw;

        app.Logger.LogError(ex, "Unhandled exception on {Path}", context.Request.Path);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Server error",
            Detail = app.Environment.IsDevelopment() ? ex.Message : "An unexpected error occurred."
        });
    }
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
