using Cookbook.Data.Seeding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;

namespace Cookbook.Web.Infrastructure.Extensions
{
    public static class WebApplicationExtensions
    {
        public static void UseDefaultRoles(this WebApplication app, IConfiguration configuration)
        {
            using IServiceScope serviceScope = app.Services.CreateScope();
            IServiceProvider serviceProvider = serviceScope.ServiceProvider;

            string adminEmail = configuration.GetValue<string>("UserSeed:AdminAccount:Email") ?? throw new ArgumentException();
            string adminPassword = configuration.GetValue<string>("UserSeed:AdminAccount:Password") ?? throw new ArgumentException();

            IdentitySeeder.SeedRoles(serviceProvider);
            IdentitySeeder.SeedAdminUser(serviceProvider, adminEmail, adminPassword);
        }
    }
}
