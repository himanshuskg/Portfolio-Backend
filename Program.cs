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
builder.Services.AddMemoryCache();
builder.Services.AddDbContext<AppDbContext>(options =>options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings")); builder.Services.Configure<SecuritySettings>(builder.Configuration.GetSection("Security"));
var securitySettings = builder.Configuration.GetSection("Security").Get<SecuritySettings>();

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
builder.Services.AddScoped<SecurityService>();
builder.Services.AddScoped<MailService>();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Add to Services
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Your React URL
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("X-HMAC-Signature"); // Allow React to see/send this header
    });
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/portfolio-log.txt",
        fileSizeLimitBytes: 10 * 1024 * 1024, // 10MB limit
        rollOnFileSizeLimit: true,            
        retainedFileCountLimit: 3)            
    .CreateLogger();
builder.Host.UseSerilog();
builder.Logging.ClearProviders();
builder.Logging.AddSerilog();
var app = builder.Build();
app.UseExceptionHandler();
app.UseCors("AllowPolicy");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    if (!context.Projects.Any())
    {
        context.Projects.Add(new Project
        {
            Title = "Cosmos Tracker",
            ShortDescription = "A .NET tool for space enthusiasts.",
            TechStack = ".NET, SQLite, React",
            GitHubUrl = "https://github.com/Himanshuskg/"
        });
        context.SaveChanges();
    }
}
try
{
    Log.Information("Starting the Cosmos Portfolio Backend...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "The application failed to start.");
}
finally
{
    Log.CloseAndFlush();
}
