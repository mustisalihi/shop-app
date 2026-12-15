using Data.Concrete.EfCore;
using Microsoft.EntityFrameworkCore;
using AppContext = ShopApp.Identity.AppContext;

namespace ShopApp.Extentions
{
    public static class MigrationManager
    {
        public static IHost MigrateDatabase(this IHost host)
        {
            using (var scope = host.Services.CreateScope())
            {
                using var appContext = scope.ServiceProvider.GetRequiredService<AppContext>();
                try
                {
                    appContext.Database.Migrate();
                }
                catch (System.Exception)
                {
                    throw;
                }
                using var shopContext = scope.ServiceProvider.GetRequiredService<ShopContext>();
                try
                {
                    shopContext.Database.Migrate();
                }
                catch (System.Exception)
                {
                    throw;
                }
            }
            return host;
        }
    }
}
