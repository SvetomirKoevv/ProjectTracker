using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectTracker.Api.Services;
using ProjectTracker.Core.Persistance;
using ProjectTracker.Core.Services;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ProjectsService, ProjectsService>();
builder.Services.AddScoped<TaskItmesService, TaskItmesService>();
builder.Services.AddScoped<UsersService, UsersService>();
builder.Services.AddScoped<TeamsService, TeamsService>();
builder.Services.AddScoped<AuthService, AuthService>();

builder.WebHost.UseUrls("https://localhost:5001");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer("Data Source=DESKTOP-RD8LV0K;User ID=svetomir;Password=svetomir;DataBase=ProjectTrackerDb;Encrypt=False;TrustServerCertificate=True;"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidIssuer = "svetomir",
            ValidAudience = "plvduni",
            IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.ASCII.GetBytes("SuperSecretKeyThatNooneWillEverGuess123!")),
            RoleClaimType = ClaimTypes.Role,
        };
    });

builder.Services.AddControllers();

var app = builder.Build();

app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();