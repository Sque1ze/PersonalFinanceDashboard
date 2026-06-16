using Microsoft.EntityFrameworkCore;
using PersonalFinanceDashboard.Data;
using PersonalFinanceDashboard.Models;
using PersonalFinanceDashboard.ViewModels.SavingsGoals;

namespace PersonalFinanceDashboard.Services;

public class SavingsGoalService : ISavingsGoalService
{
    private readonly ApplicationDbContext _context;

    public SavingsGoalService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SavingsGoal>> GetAllAsync(string userId)
    {
        return await _context.SavingsGoals
            .Where(g => g.UserId == userId)
            .OrderBy(g => g.Deadline ?? DateTime.MaxValue)
            .ThenBy(g => g.Title)
            .ToListAsync();
    }

    public async Task<SavingsGoal?> GetByIdAsync(int id, string userId)
    {
        return await _context.SavingsGoals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
    }

    public async Task<SavingsGoalFormViewModel?> GetFormModelAsync(int id, string userId)
    {
        var goal = await GetByIdAsync(id, userId);
        if (goal == null) return null;

        return new SavingsGoalFormViewModel
        {
            Id = goal.Id,
            Title = goal.Title,
            TargetAmount = goal.TargetAmount,
            CurrentAmount = goal.CurrentAmount,
            Deadline = goal.Deadline,
            Description = goal.Description
        };
    }

    public async Task CreateAsync(string userId, SavingsGoalFormViewModel model)
    {
        _context.SavingsGoals.Add(new SavingsGoal
        {
            UserId = userId,
            Title = model.Title.Trim(),
            TargetAmount = model.TargetAmount,
            CurrentAmount = model.CurrentAmount,
            Deadline = model.Deadline,
            Description = model.Description,
            CreatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(string userId, SavingsGoalFormViewModel model)
    {
        var goal = await GetByIdAsync(model.Id, userId) ?? throw new InvalidOperationException("Goal not found.");
        goal.Title = model.Title.Trim();
        goal.TargetAmount = model.TargetAmount;
        goal.CurrentAmount = model.CurrentAmount;
        goal.Deadline = model.Deadline;
        goal.Description = model.Description;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var goal = await GetByIdAsync(id, userId) ?? throw new InvalidOperationException("Goal not found.");
        _context.SavingsGoals.Remove(goal);
        await _context.SaveChangesAsync();
    }

    public async Task AddAmountAsync(string userId, AddSavingsAmountViewModel model)
    {
        var goal = await GetByIdAsync(model.GoalId, userId) ?? throw new InvalidOperationException("Goal not found.");
        goal.CurrentAmount += model.Amount;
        if (goal.CurrentAmount > goal.TargetAmount)
        {
            goal.CurrentAmount = goal.TargetAmount;
        }
        await _context.SaveChangesAsync();
    }
}
