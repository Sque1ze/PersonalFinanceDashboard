using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.Services;

namespace PersonalFinanceDashboard.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var categoryService = services.GetRequiredService<ICategoryService>();

        const string email = "test@example.com";
        const string password = "Test123!";

        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                FirstName = "Test",
                LastName = "User",
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                RegisteredAtUtc = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Cannot create test user: " + string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        await categoryService.EnsureDefaultCategoriesAsync(user.Id);

        if (!await context.Transactions.AnyAsync(t => t.UserId == user.Id))
        {
            var salary = await context.Categories.FirstAsync(c => c.UserId == user.Id && c.Name == "Зарплата" && c.Type == TransactionType.Income);
            var food = await context.Categories.FirstAsync(c => c.UserId == user.Id && c.Name == "Їжа" && c.Type == TransactionType.Expense);
            var transport = await context.Categories.FirstAsync(c => c.UserId == user.Id && c.Name == "Транспорт" && c.Type == TransactionType.Expense);

            context.Transactions.AddRange(
                new Transaction { UserId = user.Id, Title = "Monthly salary", Amount = 32000, Type = TransactionType.Income, CategoryId = salary.Id, Date = DateTime.Today.AddDays(-10), Description = "Demo income" },
                new Transaction { UserId = user.Id, Title = "Groceries", Amount = 2450, Type = TransactionType.Expense, CategoryId = food.Id, Date = DateTime.Today.AddDays(-6), Description = "Demo expense" },
                new Transaction { UserId = user.Id, Title = "Bus and taxi", Amount = 780, Type = TransactionType.Expense, CategoryId = transport.Id, Date = DateTime.Today.AddDays(-3), Description = "Demo expense" }
            );
        }

        if (!await context.SavingsGoals.AnyAsync(g => g.UserId == user.Id))
        {
            context.SavingsGoals.Add(new SavingsGoal
            {
                UserId = user.Id,
                Title = "Emergency fund",
                TargetAmount = 50000,
                CurrentAmount = 12500,
                Deadline = DateTime.Today.AddMonths(8),
                Description = "Demo savings goal"
            });
        }

        await context.SaveChangesAsync();
    }
}
