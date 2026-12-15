using TheManagementSystem.Domain.Entities;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IBudgetRepository
    {
        public Task<List<Budget>> GetAllBudgetsAsync();
        public Task<Budget?> GetBudgetByIdAsync(int id);
        public Task<List<Budget>> GetBudgetsByCategoryIdAsync(int categoryId);
        public Task<List<Budget>> GetBudgetsByPlannedAmountAsync(decimal plannedAmount);
        public Task<List<Budget>> GetBudgetsByEndDateAsync(DateOnly endDate);
        public Task<List<Budget>> GetBudgetsByStartDateAsync(DateOnly startDate);
        public Task<List<Budget>> GetBudgetsByStartAndEndDateAsync(DateOnly startDate ,DateOnly endDate);
        public Task<List<Budget>> GetUserBudgetsAsync(int userId);
        public Task<Budget?> GetUserBudgetByIdAsync(int id, int userId);
        public Task<List<Budget>> GetUserBudgetsByCategoryIdAsync(int categoryId, int userId);
        public Task<List<Budget>> GetUserBudgetsByPlannedAmountAsync(decimal plannedAmount, int userId);
        public Task<List<Budget>> GetUserBudgetsByStartDateAsync(DateOnly startDate, int useId);
        public Task<List<Budget>> GetUserBudgetsByEndDateAsync(DateOnly endDate, int userId);
        public Task<List<Budget>> GetUserBudgetsByStartDateAndEndDateAsync(DateOnly startDate, DateOnly endDate ,int userId);
        public Task<List<Budget>> GetAllBudgetsWithLoadDataAsync();
        public Task<Budget?> GetBudgetByIdWithLoadDataAsync(int id);
        public Task<List<Budget>> GetBudgetsByCategoryIdWithLoadDataAsync(int categoryId);
        public Task<List<Budget>> GetBudgetsByPlannedAmountWithLoadDataAsync(decimal plannedAmount);
        public Task<List<Budget>> GetBudgetsByStartDateWithLoadDataAsync(DateOnly startDate);
        public Task<List<Budget>> GetBudgetsByEndDateWithLoadDataAsync(DateOnly endDate);
        public Task<List<Budget>> GetBudgetsByStartAndEndDateWithLoadDataAsync(DateOnly startDate, DateOnly endDate);
        public Task<Budget?> GetUserBudgetByIdWithLoadDataAsync(int id, int userId);
        public Task<List<Budget>> GetUserBudgetsWithLoadDataAsync(int userId);
        public Task<List<Budget>> GetUserBudgetsByCategoryIdWithLoadDataAsync(int categoryId, int userId);
        public Task<List<Budget>> GetUserBudgetsByPlannedAmountWithLoadDataAsync(decimal plannedAmount, int userId);
        public Task<List<Budget>> GetUserBudgetsByStartDateWithLoadDataAsync(DateOnly startDate, int userId);
        public Task<List<Budget>> GetUserBudgetsByEndDateWithLoadDataAsync(DateOnly endDate, int userId);
        public Task<List<Budget>> GetUserBudgetsByStartAndEndDateWithLoadDataAsync(DateOnly startDate, DateOnly endDate, int userId);
        public void AddBudget(Budget budgetToAdd);
        public void UpdateBudget(Budget budgetToUpdate);
        public void DeleteBudget(Budget budgetToDelete);
    }
}
