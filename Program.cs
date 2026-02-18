using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Portfolio.Api.Configurations;
using Portfolio.Api.Data;
using Portfolio.Api.Handlers;
using Portfolio.Api.Models;
using Portfolio.Api.Services;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Logging Configuration 
Log.Logger = new LoggerConfiguration()
   .ReadFrom.Configuration(builder.Configuration) // Better to pull from appsettings.json
   .WriteTo.Console().
    WriteTo.File("logs/portfolio-log.txt",
        fileSizeLimitBytes: 10 * 1024 * 1024, // 10MB limit
        rollOnFileSizeLimit: true,
        retainedFileCountLimit: 3)
    .CreateLogger();

builder.Host.UseSerilog();

// 2. Database & Core Services
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Security Settings & DI
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
builder.Services.Configure<SecuritySettings>(builder.Configuration.GetSection("Security"));

var securitySettings = builder.Configuration.GetSection("Security").Get<SecuritySettings>();

// 4. Authentication (JWT)
builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = securitySettings.Issuer,
        ValidAudience = securitySettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securitySettings.JwtKey))
    };
});

// 5. CORS Policy (Crucial for Decoupled Apps)
builder.Services.AddCors(options => {
    options.AddPolicy("DevPolicy", policy => {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000") // Vite & CRA ports
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials() // Required if sending cookies/auth headers
              .WithExposedHeaders("X-HMAC-Signature");
    });
});

builder.Services.AddScoped<SecurityService>();
builder.Services.AddScoped<MailService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// --- MIDDLEWARE PIPELINE ORDER (DO NOT CHANGE) ---
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// CORS MUST be after Routing and before Authentication
app.UseRouting();
app.UseCors("DevPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    SeedData(context);
}

try
{
    Log.Information("Cosmos Satellite (API) Online...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Satellite Crash during startup.");
}
finally
{
    Log.CloseAndFlush();
}

// Seeding Method
void SeedData(AppDbContext context)
{
    if (!context.Projects.Any())
    {
        context.Projects.Add(new Project
        {
            Title = "Cosmos Tracker",
            ShortDescription = "A .NET tool for space enthusiasts.",
            TechStack = ".NET, SQL Server, React",
            GitHubUrl = "https://github.com/Himanshuskg/"
        });
        context.SaveChanges();
    }
}