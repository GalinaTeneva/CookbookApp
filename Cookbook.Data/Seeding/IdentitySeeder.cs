using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;

using Cookbook.Data.Configuration;
using static Cookbook.Common.ApplicationConstants;

namespace Cookbook.Data.Seeding
{
    public static class IdentitySeeder
    {
        public static string[] DefaultRoles = new[] { UserRoleName, AdminRoleName };

        public static void SeedRoles(IServiceProvider serviceProvider)
        {
            RoleManager<IdentityRole> roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (string roleName in DefaultRoles)
            {
                bool roleExists = roleManager.RoleExistsAsync(roleName)
                    .GetAwaiter()
                    .GetResult();

                if (roleExists)
                continue;

                IdentityRole identityRole = new IdentityRole(roleName);

                IdentityResult result = roleManager.CreateAsync(identityRole)
                    .GetAwaiter()
                    .GetResult();

                if (!result.Succeeded)
                    throw new InvalidOperationException($"Role {roleName} can't be created");
            }
        }

        public static void SeedAdminUser(IServiceProvider serviceProvider, string adminEmail, string adminPassword)
        {
            UserManager<IdentityUser> userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            IdentityUser? adminUser = userManager.FindByEmailAsync(adminEmail)
                .GetAwaiter()
                .GetResult();

            if (adminUser != null)
                return;

            adminUser = new IdentityUser(adminEmail)
            {
                Email = adminEmail
            };

            IdentityResult result = userManager.CreateAsync(adminUser, adminPassword)
                .GetAwaiter()
                .GetResult();

            if (!result.Succeeded)
                throw new InvalidOperationException($"Admin user {adminEmail} can't be seeded!");

            result = userManager.AddToRoleAsync(adminUser, AdminRoleName)
                .GetAwaiter()
                .GetResult();

            if (!result.Succeeded)
                throw new InvalidOperationException($"Admin user {adminEmail} can't be added to role {AdminRoleName}");
        }

        public static void SeedTestUser(IServiceProvider serviceProvider, string email, string password)
        {
            UserManager<IdentityUser> userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            CookbookDbContext context = serviceProvider.GetRequiredService<CookbookDbContext>();
            const string initializedClaimType = "TestUserCredentialsInitialized";

            string userId = UserConfiguration.SeedUser.Id;

            using var transaction = context.Database.BeginTransaction();

            IdentityUser? user = userManager.FindByIdAsync(userId).GetAwaiter().GetResult();

            bool credentialsInitialized = false;

            if (user != null)
            {
                var claims = userManager.GetClaimsAsync(user).GetAwaiter().GetResult();
                credentialsInitialized = claims.Any(claim =>
                claim.Type == initializedClaimType && claim.Value == "true");

                if(!credentialsInitialized)
                {
                    user.UserName = email;
                    user.Email = email;
                    user.EmailConfirmed = true;
                    EnsureTestUserSeedSucceeded(userManager.UpdateAsync(user).GetAwaiter().GetResult());

                    string token = userManager.GeneratePasswordResetTokenAsync(user).GetAwaiter().GetResult();
                    EnsureTestUserSeedSucceeded(userManager.ResetPasswordAsync(user, token, password).GetAwaiter().GetResult());
                }                
            }
            else
            {
                user = new IdentityUser(email)
                {
                    Id = userId,
                    Email = email,
                    EmailConfirmed = true
                };

                EnsureTestUserSeedSucceeded(userManager.CreateAsync(user, password).GetAwaiter().GetResult());
            }

            bool isInUserRole = userManager.IsInRoleAsync(user, UserRoleName).GetAwaiter().GetResult();

            if(!isInUserRole)
            {
                EnsureTestUserSeedSucceeded(userManager.AddToRoleAsync(user, UserRoleName).GetAwaiter().GetResult());
            }

            if(!credentialsInitialized)
            {
                EnsureTestUserSeedSucceeded(userManager.AddClaimAsync(user,
                new Claim(initializedClaimType, "true")).GetAwaiter().GetResult());
                transaction.Commit();
            }

            transaction.Commit();
        }

        private static void EnsureTestUserSeedSucceeded(IdentityResult result)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException("Test user could not be initialized.");
        }
    }
}
