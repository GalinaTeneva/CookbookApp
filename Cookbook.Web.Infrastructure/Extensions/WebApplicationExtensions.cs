using Cookbook.Data.Seeding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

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

            if(app.Environment.IsDevelopment())
            {
                string testEmail = configuration.GetValue<string>("UserSeed:TestUser:Email") ?? throw new ArgumentException();
                string testPassword = configuration.GetValue<string>("UserSeed:TestUser:Password") ?? throw new ArgumentException();

                IdentitySeeder.SeedTestUser(serviceProvider, testEmail, testPassword);
            }
        }
    }
}
