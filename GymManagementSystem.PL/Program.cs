using FluentValidation;
using GymManagementSystem.BLL.Services.Analytics.Classes;
using GymManagementSystem.BLL.Services.Analytics.Interfaces;
using GymManagementSystem.BLL.Services.Attachment.Classes;
using GymManagementSystem.BLL.Services.Attachment.Interfaces;
using GymManagementSystem.BLL.Services.Booking.Classes;
using GymManagementSystem.BLL.Services.Booking.Interfaces;
using GymManagementSystem.BLL.Services.Booking.Mapping;
using GymManagementSystem.BLL.Services.Members.Classes;
using GymManagementSystem.BLL.Services.Members.Intefaces;
using GymManagementSystem.BLL.Services.Members.MemberValidations;
using GymManagementSystem.BLL.Services.MemberShips.Classes;
using GymManagementSystem.BLL.Services.MemberShips.Interfaces;
using GymManagementSystem.BLL.Services.MemberShips.Mapping;
using GymManagementSystem.BLL.Services.Plans.Classes;
using GymManagementSystem.BLL.Services.Plans.Interfaces;
using GymManagementSystem.BLL.Services.Sessions.Classes;
using GymManagementSystem.BLL.Services.Sessions.Interfaces;
using GymManagementSystem.BLL.Services.Sessions.Mapping;
using GymManagementSystem.BLL.Services.Sessions.SessionValidations;
using GymManagementSystem.BLL.Services.Trainers.Classes;
using GymManagementSystem.BLL.Services.Trainers.Interface;
using GymManagementSystem.BLL.Services.Trainers.TrainerValidations;
using GymManagementSystem.DAL.Applications;
using GymManagementSystem.DAL.Data.Context;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.PL.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            #region DependencyContainer
            builder.Services.AddScoped<IPlanRepository,PlanRepository>();
            builder.Services.AddScoped(typeof(IRepository<>),typeof(Repository<>));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>(); 
            builder.Services.AddScoped<IHealthRecordRepository, HealthRecordRepository>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<ISessionService,SessionService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ITrainerService,TrainerService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped<IBookingService, BookingService>();
            builder.Services.AddScoped<IBookingRepository,BookingRepository>();
            builder.Services.AddScoped<IAnalyticService,AnalyticService>();
            builder.Services.AddScoped<IAttachmentService,AttachmentService>();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(conf =>
            {
                conf.Password.RequireLowercase = true;
                conf.Password.RequireUppercase = true;
                conf.Password.RequiredLength = 6;
                conf.User.RequireUniqueEmail = true;
                conf.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
                conf.Lockout.MaxFailedAccessAttempts = 5; 
            })
            .AddEntityFrameworkStores<GymDbContext>();
            builder.Services.ConfigureApplicationCookie(options =>
            {
                  options.LoginPath = "/Account/Login";
                  options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(2);
                options.SlidingExpiration = true;
            });
            #endregion
            #region FluentValidatorScope
            builder.Services.AddValidatorsFromAssemblyContaining<CreateMemberViewModelValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateTrainerViewModelValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<CreateSessionValidator>();
            #endregion
            builder.Services.AddAutoMapper(x =>
            {
                x.AddProfile(new SessionProfile());
                x.AddProfile(new MemberShipProfile());
                x.AddProfile(new BookingProfile());
            });
            var app = builder.Build();

            await app.SeedDataAndApplyPendingMigrations();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
