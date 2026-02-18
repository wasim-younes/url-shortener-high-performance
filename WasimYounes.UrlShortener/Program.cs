using Microsoft.EntityFrameworkCore;
using WasimYounes.UrlShortener.Data;
using WasimYounes.UrlShortener.Services;

namespace WasimYounes.UrlShortener
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. ADD THIS: Register the DbContext so the system knows about your Database
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

            // 2. Add services to the container.
            builder.Services.AddControllersWithViews();

            // Now the system can "resolve" the dependency because ApplicationDbContext is registered above
            builder.Services.AddScoped<UrlShortenerService>();

            var app = builder.Build();

            // 3. Automatic Migrations (This stays here)
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.Migrate();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles(); // Note: MapStaticAssets is fine in .NET 9, but UseStaticFiles is standard
            app.UseRouting();
            app.UseAuthorization();

            // 4. Change "Home" to "Urls" so your app starts on your table
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Urls}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
