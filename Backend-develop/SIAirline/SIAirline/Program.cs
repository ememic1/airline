using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SIAirline.Data;
using SIAirline.Middleware;
using SIAirline.Models;
using SIAirline.Repositories;
using SIAirline.Services.Implementations;
using SIAirline.Services.Interfaces;
using System.Text;
using SIAirline.Hubs; // Import your Hubs namespace

var builder = WebApplication.CreateBuilder(args);

var devCorsPolicy = "_devCorsPolicy";
var prodCorsPolicy = "_prodCorsPolicy";


builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// Add services to the container
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
                     ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))));

// Register the generic repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
// Add JWT configuration

// Register auth service
builder.Services.AddScoped<IAuthService, AuthService>();

// Register flight search services
builder.Services.AddScoped<IFlightSearchRepository, FlightSearchRepository>();
builder.Services.AddScoped<IFlightSearchService, FlightSearchService>();

// Register search service
builder.Services.AddScoped<ISearchService, SearchService>();

// Register loyalty service
builder.Services.AddScoped<ILoyaltyService, LoyaltyService>();

// Configure JWT authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
var key = Encoding.ASCII.GetBytes(jwtSettings.Secret);

Console.WriteLine("DB Connection: " + builder.Configuration.GetConnectionString("DefaultConnection"));

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddTransient<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<IFlightNotificationService, FlightNotificationService>();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SIAirline API",
        Version = "v1",
        Description = "API for the SIAirline application"
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: prodCorsPolicy, policy =>
    {
        policy.WithOrigins("https://airline-system-si.vercel.app")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Required for SignalR with authentication
    });

    options.AddPolicy(name: devCorsPolicy, policy =>
    {
        // FIX: Replaced AllowAnyOrigin() with SetIsOriginAllowed() when AllowCredentials() is used
        policy.SetIsOriginAllowed(origin => true) // Allows any origin in dev, compatible with AllowCredentials
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Required for SignalR with authentication
    });
});


builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        ClockSkew = TimeSpan.Zero
    };
    // Add SignalR JWT authentication handling
    x.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];

            // If the request is for the hub...
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) &&
                (path.StartsWithSegments("/chatHub"))) // Match the hub path
            {
                // Read the token out of the query string
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// Add authorization
builder.Services.AddAuthorization(options =>
{
    // Add policy-based authorization if needed
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("AdminOrEmployee", policy =>
        policy.RequireRole("Admin", "Employee"));
});

builder.Services.AddControllers();

// --- Add SignalR services ---
builder.Services.AddSignalR();

// Add Flight Status Update Services
builder.Services.AddSingleton<FlightStatusUpdateIntervalService>();
builder.Services.AddHostedService<FlightStatusUpdateService>();

var app = builder.Build();

// Enable Swagger middleware
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("swagger/v1/swagger.json", "SIAirline API v1");
        options.RoutePrefix = string.Empty; // This makes Swagger available at the root URL
    });
}

// Configure CORS policy based on environment
if (app.Environment.IsDevelopment())
{
    app.UseCors(devCorsPolicy);
}
else if (app.Environment.IsProduction())
{
    app.UseCors(prodCorsPolicy);
}
else
{
    throw new Exception("Unknown environment. Please set the ASPNETCORE_ENVIRONMENT variable.");
}

// Global exception handling
app.UseGlobalExceptionHandling();

// --- Place UseStaticFiles() BEFORE UseRouting() ---
app.UseStaticFiles(); // <--- MOVED THIS LINE

app.UseRouting(); // <--- UseRouting() comes after UseStaticFiles()

// After builder.Build() and before app.Run(), add:
app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();


// --- Map your SignalR Hub endpoint ---
app.MapHub<SupportChatHub>("/api/supportchathub"); // Ili neka druga putanja

// Configure the HTTP request pipeline
app.MapControllers();
app.Run();
