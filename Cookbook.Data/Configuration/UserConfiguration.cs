using Microsoft.AspNetCore.Identity;

namespace Cookbook.Data.Configuration
{
    public class UserConfiguration
    {
        public static readonly IdentityUser SeedUser = new IdentityUser
        {
            Id = "4dd95024-058e-44aa-a548-8d28b38a6e41"
        };
    }
}
