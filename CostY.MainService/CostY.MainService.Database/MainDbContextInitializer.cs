using CostY.MainService.Database.Entities;
using CostY.MainService.Database.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CostY.MainService.Database
{
    public static class MainDbContextInitializer
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetService<MainDbContext>();

            await context.Database.MigrateAsync();
        }

        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetService<MainDbContext>();

            await SeedCategoriesAsync(context);
            await SeedAccountsAsync(context);

            await context.SaveChangesAsync();
        }

        private static async Task SeedCategoriesAsync(MainDbContext context)
        {
            if (context.Categories.Any())
            {
                return;
            }

            var categoriesPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "Categories.json");
            using var stream = File.OpenRead(categoriesPath);

            var options = new JsonSerializerOptions
            { 
                PropertyNameCaseInsensitive = true, 
                Converters = { new JsonStringEnumConverter() } 
            };

            var categories = await JsonSerializer.DeserializeAsync<List<Category>>(stream);

            await context.Categories.AddRangeAsync(categories);
        }

        private static async Task SeedAccountsAsync(MainDbContext context)
        {
            if (context.Accounts.Any())
            {
                return;    
            }

            var accountsPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "Accounts.json");
            using var stream = File.OpenRead(accountsPath);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var accounts = await JsonSerializer.DeserializeAsync<List<Account>>(stream, options);

            await context.Accounts.AddRangeAsync(accounts);
        }
    }
}
