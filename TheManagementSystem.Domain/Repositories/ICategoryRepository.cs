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
        public Task<List<Category>> GetAllCategoriesWithLoadDataAsync();
        public Task<Category?> GetCategoryByIdWithLoadDataAsync(int id);
        public Task<List<Category>> GetCategoriesByNameWithLoadDataAsync(string name);
        public Task<List<Category>> GetCategoriesByTypeWithLoadDataAsync(TransactionType type);
        public Task<List<Category>> GetUserCategoriesByIdWithLoadDataAsync(int userId);
        public Task<Category?> GetUserCategoryByIdWithLoadDataAsync(int id, int userId);
        public Task<Category?> GetUserCategoryByNameWithLoadDataAsync(string name, int userId);
        public Task<List<Category>> GetUserCategoriesByTypeWithLoadDataAsync(TransactionType type, int userId);
        public void AddCategory(Category categoryToAdd);
        public void UpdateCategoryAsync(Category categoryToUpdate);
        public  void DeleteCategoryAsync(Category categoryToDelete);
    }
}