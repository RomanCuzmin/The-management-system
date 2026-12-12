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
        public async Task<List<Budget>> GetAllBudgetsWithDetailsAsync() => await _context.Budgets.Include(x => x.Category).ToListAsync();
        public async Task<Budget?> GetBudgetByIdWithDetailsAsync(int id) => await _context.Budgets.Include(x => x.Category).SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Budget>> GetBudgetsByCategoryIdWithDetailsAsync(int categoryId) => await _context.Budgets.Include(x => x.Category).Where(x => x.CategoryId == categoryId).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByStartDateWithDetailsAsync(DateOnly startDate) => await _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByEndDateWithDetailsAsync(DateOnly endDate) => await _context.Budgets.Include(x => x.Category).Where(x => x.EndDate == endDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByStartAndEndDateWithDetailsAsync(DateOnly startDate, DateOnly endDate) => await _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate && x.EndDate == endDate).ToListAsync();
        public async Task<List<Budget>> GetBudgetsByPlannedAmountWithDetailsAsync(decimal plannedAmount) => await _context.Budgets.Include(x => x.Category).Where(x => x.PlannedAmount == plannedAmount).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsWithDetailsAsync(int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.UserId == userId).ToListAsync();
        public async Task<Budget?> GetUserBudgetByIdWithDetailsAsync(int id, int userId) => await _context.Budgets.Include(x => x.Category).SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Budget>> GetUserBudgetsByCategoryIdWithDetailsAsync(int categoryId, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.CategoryId == categoryId && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByStartDateWithDetailsAsync(DateOnly startDate, int userId) => await  _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByEndDateWithDetailsAsync(DateOnly endDate, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.EndDate == endDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByStartAndEndDateWithDetailsAsync(DateOnly startDate, DateOnly endDate, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.StartDate == startDate && x.EndDate == endDate && x.UserId == userId).ToListAsync();
        public async Task<List<Budget>> GetUserBudgetsByPlannedAmountWithDetailsAsync(decimal plannedAmount, int userId) => await _context.Budgets.Include(x => x.Category).Where(x => x.PlannedAmount == plannedAmount && x.UserId == userId).ToListAsync();
        public async Task AddBudgetAsync(Budget budgetToAdd) => await _context.Budgets.AddAsync(budgetToAdd);
        public void UpdateBudget(Budget budgetToUpdate) => _context.Budgets.Update(budgetToUpdate);
        public void DeleteBudget(Budget budgetToDelete) => _context.Budgets.Remove(budgetToDelete);

        public async Task AddBudgetAndSaveAsync(Budget budgetToAdd)
        {
            await _context.Budgets.AddAsync(budgetToAdd);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBudgetAndSaveAsync(Budget budgetToUpdate)
        {
            _context.Budgets.Update(budgetToUpdate);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBudgetAndSaveAsync(Budget budgetToDelete)
        {
            _context.Budgets.Remove(budgetToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
