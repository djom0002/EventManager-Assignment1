using Assignment1_EventSignup.Services;
using Assignment1_EventSignup.Data;
using Microsoft.EntityFrameworkCore;

namespace Assignment1_EventSignup
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<BlobStorageService>();

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null);
                    }));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            // Enables controllers that use attribute routing.
            app.MapControllers();

            // Keeps the original Home and Privacy routes working.
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            // Creates and seeds the database when the application starts.
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                try
                {
                    var context =
                        services.GetRequiredService<ApplicationDbContext>();

                    DbInitializer.Initialize(context);
                }
                catch (Exception exception)
                {
                    var logger =
                        services.GetRequiredService<ILogger<Program>>();

                    logger.LogError(
                        exception,
                        "An error occurred while creating or seeding the database.");
                }
            }

            app.Run();
        }
    }
}