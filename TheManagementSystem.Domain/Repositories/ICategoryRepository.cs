using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;

namespace TheManagementSystem.Domain.Repositories
{
    public interface ICategoryRepository
    {
        public Task<List<Category>> GetAllCategoriesAsync();
        public Task<Category?> GetCategoryByIdAsync(int id);
        public Task<List<Category>> GetCategoriesByNameAsync(string name);
        public Task<List<Category>> GetCategoriesByTypeAsync(TransactionType type);
        public Task<List<Category>> GetUserCategoriesAsync(int userId);
        public Task<Category?> GetUserCategoryByIdAsync(int id, int userId);
        public Task<Category?> GetUserCategoriesByNameAsync(string name, int userId);
        public Task<List<Category>> GetUserCategoriesByTypeAsync(TransactionType type, int userId);
        public Task<List<Category>> GetAllCategoriesWithDetailsAsync();
        public Task<Category?> GetCategoryByIdWithDetailsAsync(int id);
        public Task<List<Category>> GetCategoriesByNameWithDetailsAsync(string name);
        public Task<List<Category>> GetCategoriesByTypeWithDetailsAsync(TransactionType type);
        public Task<List<Category>> GetUserCategoriesByIdWithDetailsAsync(int userId);
        public Task<Category?> GetUserCategoryByIdWithDetailsAsync(int id, int userId);
        public Task<Category?> GetUserCategoryByNameWithDetailsAsync(string name, int userId);
        public Task<List<Category>> GetUserCategoriesByTypeWithDetailsAsync(TransactionType type, int userId);
        public Task AddCategoryAsync(Category categoryToAdd);
        public void UpdateCategoryAsync(Category categoryToUpdate);
        public  void DeleteCategoryAsync(Category categoryToDelete);
        public Task AddCategoryAndSaveAsync(Category categoryToAdd);
        public Task UpdateCategoryAndSaveAsync(Category categoryToUpdate);
        public Task DeleteCategoryAndSaveAsync(Category categoryToDelete);
    }
}