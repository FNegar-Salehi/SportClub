using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SportClubProject.Application.Interfaces;
using SportClubProject.Application.MapperProfile;
using SportClubProject.Application.Services;
using SportClubProject.Infrastructure.Contexts;
using SportClubProject.Infrastructure.Interfaces;
using SportClubProject.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Authentication and Authorization
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(op => {
        op.LoginPath = "/User/Login";
    });
builder.Services.AddAuthorization();

builder.Services.AddDbContext<SportClubDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("SpDb"));
});

builder.Services.AddScoped<IAthleteService,AthleteService>();
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ITrainingSessionService, TrainingSessionService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITrainingPlanService, TrainingPlanService>();
builder.Services.AddScoped<IAthletePlanService, AthletePlanService>();

builder.Services.AddScoped<IAthleteRepository,AthleteRepository>();
builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();  
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<IBranchRepository, BranchRepository>();
builder.Services.AddScoped<ITrainingSessionRepository, TrainingSessionRepository>();
builder.Services.AddScoped<ITrainingPlanRepository, TrainingPlanRepository>();
builder.Services.AddScoped<IAthletePlanRepository, AthletePlanRepository>();

// Auto mapper
builder.Services.AddAutoMapper(typeof(AthleteProfile));
builder.Services.AddAutoMapper(typeof(TrainerProfile));
builder.Services.AddAutoMapper(typeof(UserProfile));
builder.Services.AddAutoMapper(typeof(BookingProfile));
builder.Services.AddAutoMapper(typeof(BranchProfile));
builder.Services.AddAutoMapper(typeof(TrainingSessionProfile));
builder.Services.AddAutoMapper(typeof(TrainingPlanProfile));
builder.Services.AddAutoMapper(typeof(AthletePlanProfile));

var app = builder.Build();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=User}/{action=Login}");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


