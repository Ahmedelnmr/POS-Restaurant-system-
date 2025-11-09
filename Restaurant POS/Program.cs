using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Restaurant_POS.Models;

namespace Restaurant_POS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(2);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();
            var imagesPath = @"D:\POS_Images";
            if (Directory.Exists(imagesPath))
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(imagesPath),
                    RequestPath = "/images"
                });
            }

            app.UseRouting();

            app.UseAuthorization();
            app.UseSession();
            app.Use(async (context, next) =>
            {
                var path = context.Request.Path.Value?.ToLower();
                var isLoggedIn = context.Session.GetString("IsLoggedIn") == "true";

                // ?????? ????? ????? ?????? ???????? ???????
                if (path != null && (path.Contains("/account/login") ||
                    path.Contains("/css") ||
                    path.Contains("/js") ||
                    path.Contains("/images") ||
                    path.Contains("/lib")))
                {
                    await next();
                    return;
                }

                // ????? ????? ??? Login ??? ?? ??? ???? ????
                if (!isLoggedIn && path != "/account/login")
                {
                    context.Response.Redirect("/Account/Login");
                    return;
                }

                await next();
            });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
