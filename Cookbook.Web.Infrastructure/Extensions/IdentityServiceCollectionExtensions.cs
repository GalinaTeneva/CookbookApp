using Cookbook.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Cookbook.Web.Infrastructure.Extensions
{
    public static class IdentityServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationIdentity(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentity<IdentityUser, IdentityRole>(options =>
            {
                ConfigureIdentityOptions(configuration, options);
            })
                .AddRoles<IdentityRole>()
                .AddUserManager<UserManager<IdentityUser>>()
                .AddSignInManager<SignInManager<IdentityUser>>()
                .AddDefaultTokenProviders()
                .AddDefaultUI()
                .AddEntityFrameworkStores<CookbookDbContext>();

            return services;
        }

        private static void ConfigureIdentityOptions(IConfiguration configuration, IdentityOptions options)
        {
            options.SignIn.RequireConfirmedAccount = configuration.GetValue<bool>("IdentitySettings:SignIn:RequireConfirmedAccount");
            options.Password.RequireDigit = configuration.GetValue<bool>("IdentitySettings:Password:RequireDigit");
            options.Password.RequiredLength = configuration.GetValue<int>("IdentitySettings:Password:RequiredLength");
            options.Password.RequireNonAlphanumeric = configuration.GetValue<bool>("IdentitySettings:Password:RequireNonAlphanumeric");
            options.Password.RequireUppercase = configuration.GetValue<bool>("IdentitySettings:Password:RequireUppercase");
            options.Password.RequireLowercase = configuration.GetValue<bool>("IdentitySettings:Password:RequireLowercase");
            options.Password.RequiredUniqueChars = configuration.GetValue<int>("IdentitySettings:Password:RequiredUniqueChars");
            options.User.RequireUniqueEmail = configuration.GetValue<bool>("IdentitySettings:User:RequireUniqueEmail");
            options.Stores.MaxLengthForKeys = configuration.GetValue<int>("IdentitySettings:Stores:MaxLengthForKeys");
        }
    }
}
