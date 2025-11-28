using GymManagementBLL;
using GymManagementBLL.Services.AttachmentService;
using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Data.DataSeed;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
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

            // Register you dbcontext (DI), if you want to write connection string in the class just delete the options
            builder.Services.AddDbContext<GymDbContext>(options => // use any database you want and change it here not in contexts
            {
                #region Ways Of Connections
                //options.UseInMemoryDatabase()
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                //options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]); 
                #endregion
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            #region Repositories (Not Used after unit of work)
            // When you ask any type of Generic you will take the implementation of the same type
            //builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            //builder.Services.AddScoped<IPlanRepository, PlanRepository>(); // use generive of AddScoped because the Plan is not generic 
            #endregion

            // Add Auto Mapper
            builder.Services.AddAutoMapper(A => A.AddProfile(new MappingProfiles()));

            builder.Services.AddScoped<ISessionRepository,SessionRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAccountService,  AccountService>(); 
            builder.Services.AddScoped<IAttachmentService>(provider => // For upload and delete files
            {
                var env = provider.GetRequiredService<IWebHostEnvironment>();
                return new AttachmentService(env.WebRootPath);
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
            {
                // the default :
                //config.Password.RequiredLength = 6; // Minimum Lenght
                //config.Password.RequireUppercase = true;
                //config.Password.RequireLowercase = true;

                config.User.RequireUniqueEmail = true;  
            }) // Register all services that needs -> cookies users passwords sign in, out, tokens
                            .AddEntityFrameworkStores<GymDbContext>(); // 

            builder.Services.ConfigureApplicationCookie(options =>
            {
                //options.LoginPath = "/Account/Login";// default // if the user not authenticated
                //options.AccessDeniedPath = "/Account/AccessDenied"; // default // if the user not authorized
            });


            var app = builder.Build();


            #region Migrate Database - Data Seeding
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var PendingMigrations = dbContext.Database.GetPendingMigrations();
            if(PendingMigrations?.Any() ?? false)
                dbContext.Database.Migrate();

            GymDbContextSeeding.SeedData(dbContext);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); // must add to container (register )
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            IdentityDbContextSeeding.SeedData(roleManager, userManager);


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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            //app.MapControllerRoute(
            //    name: "Trainers", // It can use in RedirectToRoute in action -> redirect RedirectToRoute("Trainers") or RedirectToRoute("Trainers", new {action "GetTrainers"})
            //    pattern: "coach/{action}", // if we type coach it will go through this route
            //    defaults: new { controller = "Trainer", action = "Index" }
            //    );

            app.MapControllerRoute(
                name: "default", // if he didn't find any route it will go to default
                pattern: "{controller=Account}/{action=Login}/{id?}") // can add constrain id:int?, name:maxLenght(10)? // if he was bigger than 10 it will not be a valid route
                .WithStaticAssets();

            app.Run();
        }
    }
}
