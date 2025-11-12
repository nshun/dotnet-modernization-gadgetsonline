
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace GadgetsOnline
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection string configuration
            var connectionString = builder.Configuration.GetConnectionString("GadgetsOnlineEntities")
                ?? "Data Source=GadgetsOnline.db";

            // Store connection string for Entity Framework 6 usage
            builder.Configuration["ConnectionStrings:GadgetsOnlineEntities"] = connectionString;

            // Add services to the container
            builder.Services.AddDbContext<GadgetsOnline.Models.GadgetsOnlineEntities>(options =>
                options.UseSqlite(connectionString));
            builder.Services.AddScoped<GadgetsOnline.Services.Inventory>();
            builder.Services.AddScoped<GadgetsOnline.Services.ShoppingCart>();
            builder.Services.AddScoped<GadgetsOnline.Services.OrderProcessing>();
            builder.Services.AddSession();
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Initialize database
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<GadgetsOnline.Models.GadgetsOnlineEntities>();
                db.Database.EnsureCreated();
                new GadgetsOnline.Models.GadgetsOnlineDBInitializer().SeedData(db);
            }

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
                app.UseHttpsRedirection();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();

            app.UseAuthorization();

            // Register areas
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            // Register default route
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
