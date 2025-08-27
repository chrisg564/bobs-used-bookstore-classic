
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Data.Entity;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration from appsettings.json and environment variables
            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Register the connection string for EF6
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
            builder.Services.AddSingleton<string>(connectionString);
            builder.Services.AddSingleton<ApplicationDbContext>(provider =>
                new ApplicationDbContext(provider.GetRequiredService<string>()));

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options =>
                {
                    // Configure MVC options here if needed
                });

            // Add bundling and minification
            // In ASP.NET Core, bundling is typically handled by tools like webpack, gulp, etc.
            // For now, we'll skip the bundling configuration as WebOptimizer is not available

            // Add application settings from Web.config
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

            // Add logging
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            // Add service configurations based on environment
            var environment = builder.Configuration["Environment"] ?? "Development";
            var authService = builder.Configuration["Services/Authentication"] ?? "local";
            var dbService = builder.Configuration["Services/Database"] ?? "local";
            var fileService = builder.Configuration["Services/FileService"] ?? "local";
            var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
            var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

            // Configure services based on environment settings
            if (authService == "aws")
            {
                // Configure AWS authentication if needed
            }

            if (fileService == "aws")
            {
                // Configure AWS file service if needed
            }

            var app = builder.Build();

            // Configure the HTTP request pipeline (formerly Configure method)
            if (app.Environment.IsDevelopment() || environment == "Development")
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Use WebOptimizer middleware
            // WebOptimizer is not available, so we'll skip this middleware

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });

            // Global error handling
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature?.Error;

                    logger.LogError(exception, "An unhandled exception occurred");

                    await context.Response.WriteAsync("An error occurred. Please try again later.");
                });
            });

            app.Run();
        }
    }

    public class ConfigurationManager
    {
        public static IConfiguration Configuration { get; set; }
    }

    // Application settings from Web.config
    public class AppSettings
    {
        public string Environment { get; set; } = "Development";
        public string AuthenticationService { get; set; } = "local";
        public string DatabaseService { get; set; } = "local";
        public string FileService { get; set; } = "local";
        public string ImageValidationService { get; set; } = "local";
        public string LoggingService { get; set; } = "local";
        public CognitoSettings Cognito { get; set; } = new CognitoSettings();
        public FileSettings Files { get; set; } = new FileSettings();
    }

    public class CognitoSettings
    {
        public string LocalClientId { get; set; }
        public string AppRunnerClientId { get; set; }
        public string MetadataAddress { get; set; }
        public string CognitoDomain { get; set; }
    }

    public class FileSettings
    {
        public string BucketName { get; set; }
        public string CloudFrontDomain { get; set; }
    }

    // ApplicationDbContext placeholder - replace with your actual DbContext
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(string connectionString) : base(connectionString)
        {
            // Initialize EF6 context with connection string
            Database.Connection.ConnectionString = connectionString;
        }
    }

    // These classes would typically be moved to separate files in a real application
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            // This method is kept for reference but is not used in ASP.NET Core
            // Filters are now registered in Program.cs via builder.Services.AddMvc().AddMvcOptions
        }
    }

    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            // This method is kept for reference but is not used in ASP.NET Core
            // Routes are now registered in Program.cs via app.UseEndpoints
        }
    }

    public static class BundleConfig
    {
        public static void RegisterBundles(BundleCollection bundles)
        {
            // This method is kept for reference but is not used in ASP.NET Core
            // Bundles are now handled by WebOptimizer or other front-end tools
        }
    }

    // These classes are needed for compatibility with the old code
    public class GlobalFilterCollection
    {
    }

    public class RouteCollection
    {
    }

    public class BundleCollection
    {
    }
}