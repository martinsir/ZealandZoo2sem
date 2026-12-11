using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ZealandZooLib.model;
using ZealandZooLib.repo;
using ZealanZoo.Data;

namespace ZealanZoo
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ZealandProjectsContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            //builder.Services.AddScoped<ZealandZooLib.repo.EventRepo>();

            // Register repositories
            builder.Services.AddScoped<EventRepo>();
            builder.Services.AddScoped<OpeningHourRepo>();
            builder.Services.AddScoped<UserRepo>();
            builder.Services.AddScoped<RegistrationRepo>();

            // Register the password hashing service
            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            // Add services to the container.
            builder.Services.AddRazorPages();

            // Configure cookie-based authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                });


            var app = builder.Build();

            // Initialize test accounts in Development
            if (app.Environment.IsDevelopment() &&
                app.Configuration.GetValue<bool>("TestUsers:Enabled"))
            {
                TestUserInitializer.Initialize(
                    app.Services,
                    app.Configuration);
            }


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            // Identify the logged-in user from the authentication cookie
            app.UseAuthentication();

            // Check whether the user has permission to access a page
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
