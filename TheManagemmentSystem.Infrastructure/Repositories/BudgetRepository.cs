using Microsoft.EntityFrameworkCore;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly ApplicationDbContext _context;
        public BudgetRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<Budget>> GetAllBudgetsAsync() => await _context.Budgets.ToListAsync();
        public async Task<Budget?> GetBudgetByIdAsync(int id) => await _context.Budgets.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Budget>> GetBudgetsByCategoryIdAsync(int categoryId) => await _context.Budgets.Where(x => x.CategoryId == categoryId).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByPlannedAmountAsync(decimal plannedAmount) => await _context.Budgets.Where(x => x.PlannedAmount == plannedAmount).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByStartDateAsync(DateOnly startDate) => await _context.Budgets.Where(x =>x.StartDate == startDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByEndDateAsync(DateOnly endDate) => await _context.Budgets.Where(x => x.EndDate == endDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByStartAndEndDateAsync(DateOnly startDate, DateOnly endDate) => await _context.Budgets.Where(x =>x.StartDate == startDate && x.EndDate == endDate).ToListAsync();
        public Task<List<Budget>> GetUserBudgetsAsync(int userId) => _context.Budgets.Where(x => x.UserId == userId).ToListAsync();
        public async Task<Budget?> GetUserBudgetByIdAsync(int id, int userId) => await _context.Budgets.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Budget>> GetUserBudgetsByCategoryIdAsync(int categoryId, int userId) => await _context.Budgets.Where(x => x.CategoryId == categoryId && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByPlannedAmountAsync(decimal plannedAmount, int userId) => await _context.Budgets.Where(x => x.PlannedAmount == plannedAmount && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByStartDateAsync(DateOnly startDate, int useId) => await _context.Budgets.Where(x => x.StartDate == startDate && x.UserId == useId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByEndDateAsync(DateOnly endDate, int userId) => await _context.Budgets.Where(x => x.EndDate == endDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByStartDateAndEndDateAsync(DateOnly startDate, DateOnly endDate, int userId) => await _context.Budgets.Where(x => x.StartDate == startDate && x.EndDate == endDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetAllBudgetsWithLoadDataAsync() => await _context.Budgets.Include(x => x.Category).ToListAsync();
        public async Task<Budget?> GetBudgetByIdWithLoadDataAsync(int id) => await _context.Budgets.Include(x => x.Category).SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Budget>> GetBudgetsByCategoryIdWithLoadDataAsync(int categoryId) => await _context.Budgets.Include(x => x.Category).Where(x => x.CategoryId == categoryId).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByStartDateWithLoadDataAsync(DateOnly startDate) => await _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByEndDateWithLoadDataAsync(DateOnly endDate) => await _context.Budgets.Include(x => x.Category).Where(x => x.EndDate == endDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByStartAndEndDateWithLoadDataAsync(DateOnly startDate, DateOnly endDate) => await _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate && x.EndDate == endDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByPlannedAmountWithLoadDataAsync(decimal plannedAmount) => await _context.Budgets.Include(x => x.Category).Where(x => x.PlannedAmount == plannedAmount).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsWithLoadDataAsync(int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.UserId == userId).ToListAsync();
        public async Task<Budget?> GetUserBudgetByIdWithLoadDataAsync(int id, int userId) => await _context.Budgets.Include(x => x.Category).SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Budget>> GetUserBudgetsByCategoryIdWithLoadDataAsync(int categoryId, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.CategoryId == categoryId && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByStartDateWithLoadDataAsync(DateOnly startDate, int userId) => await  _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByEndDateWithLoadDataAsync(DateOnly endDate, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.EndDate == endDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByStartAndEndDateWithLoadDataAsync(DateOnly startDate, DateOnly endDate, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate && x.EndDate == endDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByPlannedAmountWithLoadDataAsync(decimal plannedAmount, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.PlannedAmount == plannedAmount && x.UserId == userId).ToListAsync();
        public void AddBudget(Budget budgetToAdd) =>  _context.Budgets.Add(budgetToAdd);
        public void UpdateBudget(Budget budgetToUpdate) => _context.Budgets.Update(budgetToUpdate);
        public void DeleteBudget(Budget budgetToDelete) => _context.Budgets.Remove(budgetToDelete);
    }
}
