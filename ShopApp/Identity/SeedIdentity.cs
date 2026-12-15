using Business.Abstract;
using Microsoft.AspNetCore.Identity;

namespace ShopApp.Identity
{
    public static class SeedIdentity
    {
        public static async Task Seed(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, ICartService cartService, IConfiguration configuration)
        {
            var roles = configuration.GetSection("Data:Roles").GetChildren().Select(i=>i.Value).ToArray();

            foreach (var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
            var users = configuration.GetSection("Data:Users");
            foreach (var section in users.GetChildren())
            {
                var username = section.GetValue<string>("Username");
                var email = section.GetValue<string>("Email");
                var password = section.GetValue<string>("Password");
                var role = section.GetValue<string>("Role");
                var firstname = section.GetValue<string>("Firstname");
                var lastname = section.GetValue<string>("Lastname");
                if (await userManager.FindByNameAsync(username) == null)
                {
                    var user = new User()
                    {
                        FirstName = firstname,
                        LastName = lastname,
                        UserName = username,
                        Email = email,
                        EmailConfirmed = true
                    };
                    var result = await userManager.CreateAsync(user, password);
                    if (result.Succeeded)
                    {
                        await userManager.AddToRoleAsync(user, role);
                        cartService.InitializeCart(user.Id);
                    }
                }
            }
        }
    }
}
