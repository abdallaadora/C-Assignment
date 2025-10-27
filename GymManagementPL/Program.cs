using GymManagementBLL;
using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementDAL.Data.Context;
using GymManagementDAL.Data.DataSeed;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementPL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                //options.UseSqlServer("Server= . ; Database = GymManagementSystem; Trusted_Connection = true ; TrustServerCertificate = true");
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnention"]);
                //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnention"]);
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnention"));
            });

            //builder.Services.AddScoped<GenericRepository<Member>, GenericRepository<Member>>(); 
            //builder.Services.AddScoped( typeof(GenericRepository<>), typeof(GenericRepository<>) );
            //builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            //builder.Services.AddScoped<IPlanRepository, PlanRepository>(); 
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddAutoMapper(X => X.AddProfile(new MappingProfile()));
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<ISessionService, SessionService>();

            var app = builder.Build();

            #region Seed Data - Migrate DataBase
            using var Scoped = app.Services.CreateScope();

            var dbContext = Scoped.ServiceProvider.GetRequiredService<GymDbContext>();
            var PendingMigarations = dbContext.Database.GetPendingMigrations();
            if (PendingMigarations?.Any() ?? false)
                dbContext.Database.Migrate();

            GymDbContextDataSeeding.SeedData(dbContext);

            #endregion

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
