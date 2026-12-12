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
        public Task<List<Budget>> GetAllBudgetsWithDetailsAsync();
        public Task<Budget?> GetBudgetByIdWithDetailsAsync(int id);
        public Task<List<Budget>> GetBudgetsByCategoryIdWithDetailsAsync(int categoryId);
        public Task<List<Budget>> GetBudgetsByPlannedAmountWithDetailsAsync(decimal plannedAmount);
        public Task<List<Budget>> GetBudgetsByStartDateWithDetailsAsync(DateOnly startDate);
        public Task<List<Budget>> GetBudgetsByEndDateWithDetailsAsync(DateOnly endDate);
        public Task<List<Budget>> GetBudgetsByStartAndEndDateWithDetailsAsync(DateOnly startDate, DateOnly endDate);
        public Task<Budget?> GetUserBudgetByIdWithDetailsAsync(int id, int userId);
        public Task<List<Budget>> GetUserBudgetsWithDetailsAsync(int userId);
        public Task<List<Budget>> GetUserBudgetsByCategoryIdWithDetailsAsync(int categoryId, int userId);
        public Task<List<Budget>> GetUserBudgetsByPlannedAmountWithDetailsAsync(decimal plannedAmount, int userId);
        public Task<List<Budget>> GetUserBudgetsByStartDateWithDetailsAsync(DateOnly startDate, int userId);
        public Task<List<Budget>> GetUserBudgetsByEndDateWithDetailsAsync(DateOnly endDate, int userId);
        public Task<List<Budget>> GetUserBudgetsByStartAndEndDateWithDetailsAsync(DateOnly startDate, DateOnly endDate, int userId);
        public Task AddBudgetAsync(Budget budgetToAdd);
        public void UpdateBudget(Budget budgetToUpdate);
        public void DeleteBudget(Budget budgetToDelete);
        public Task AddBudgetAndSaveAsync(Budget budgetToAdd);
        public Task UpdateBudgetAndSaveAsync(Budget budgetToUpdate);
        public Task DeleteBudgetAndSaveAsync(Budget budgetToDelete);
    }
}
