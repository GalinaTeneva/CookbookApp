using Cookbook.Data.Seeding;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;

namespace Cookbook.Web.Infrastructure.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication UseDefaultRoles(this WebApplication app)
        {
            using IServiceScope serviceScope = app.Services.CreateScope();
            IServiceProvider serviceProvider = serviceScope.ServiceProvider;

            IdentitySeeder.SeedRoles(serviceProvider);

            return app;
        }
    }
}
