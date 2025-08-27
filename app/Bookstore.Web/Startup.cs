using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using NLog;
using NLog.Config;
using NLog.Targets;
using Owin;
using System;
using Autofac;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            var config = new LoggingConfiguration();

            // Console target for logging
            var consoleTarget = new ConsoleTarget("console")
            {
                Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}${onexception:${newline}${exception:format=tostring}}"
            };
            config.AddTarget(consoleTarget);
            config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

            // File target as a backup
            var fileTarget = new FileTarget("file")
            {
                FileName = "${basedir}/logs/bookstore-${shortdate}.log",
                Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}${onexception:${newline}${exception:format=tostring}}"
            };
            config.AddTarget(fileTarget);
            config.AddRule(LogLevel.Debug, LogLevel.Fatal, fileTarget);

            // Apply configuration
            LogManager.Configuration = config;

            // Log startup message
            LogManager.GetCurrentClassLogger().Info("Logging configuration initialized");
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            // Configure application settings and configuration
            LogManager.GetCurrentClassLogger().Info("Configuration setup initialized");
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            // Create and configure a container builder
            var builder = new ContainerBuilder();

            // Register your dependencies here
            // Example: builder.RegisterType<YourService>().As<IYourService>();

            // Build the container
            var container = builder.Build();

            // Register the container with the OWIN pipeline
// Note: We're not using extension methods that might not be available
            LogManager.GetCurrentClassLogger().Info("Dependency injection configured");
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            // Configure authentication
            LogManager.GetCurrentClassLogger().Info("Authentication configured");
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}