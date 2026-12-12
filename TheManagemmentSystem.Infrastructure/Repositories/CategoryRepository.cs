using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context; 

        public CategoryRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<Category>> GetAllCategoriesAsync() => await _context.Categories.ToListAsync();
        public async Task<Category?> GetCategoryByIdAsync(int id) => await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        public Task<List<Category>> GetCategoriesByNameAsync(string name) => _context.Categories.Where(x => x.Name == name).ToListAsync();
        public Task<List<Category>> GetCategoriesByTypeAsync(TransactionType type) => _context.Categories.Where(x => x.Type == type).ToListAsync();
        public async Task<List<Category>> GetUserCategoriesAsync(int userId) => await _context.Categories.Where(x => x.UserId == userId).ToListAsync();
        public async Task<Category?> GetUserCategoryByIdAsync(int id, int userId) => await _context.Categories.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<Category?> GetUserCategoriesByNameAsync(string name, int userId) => await _context.Categories.SingleOrDefaultAsync(x => x.Name == name && x.UserId == userId);
        public async Task<List<Category>> GetUserCategoriesByTypeAsync(TransactionType type, int userId) => await _context.Categories.Where(x => x.Type == type && x.UserId == userId).ToListAsync();
        public async Task<List<Category>> GetAllCategoriesWithDetailsAsync() => await _context.Categories
                                                                               .Include(x => x.Tags)
                                                                               .Include(x => x.Transactions)
                                                                               .Include(x => x.Budgets)
                                                                               .Include(x => x.PayStubs)
                                                                               .ToListAsync();
        public async Task<Category?> GetCategoryByIdWithDetailsAsync(int id) => await _context.Categories
                                                                       .Include(x => x.Tags)
                                                                       .Include(x => x.Transactions)
                                                                       .Include(x => x.Budgets)
                                                                       .Include(x => x.PayStubs)
                                                                       .SingleOrDefaultAsync(x => x.Id == id); 
        public async Task<List<Category>> GetCategoriesByNameWithDetailsAsync(string name) =>await _context.Categories
                                                                                            .Include(x => x.Tags)
                                                                                            .Include(x => x.Transactions)
                                                                                            .Include(x => x.Budgets)
                                                                                            .Include(x => x.PayStubs)
                                                                                            .Where(x => x.Name == name)
                                                                                            .ToListAsync();
        public async Task<List<Category>> GetCategoriesByTypeWithDetailsAsync(TransactionType type) => await _context.Categories
                                                                                                      .Include(x => x.Tags)
                                                                                                      .Include(x => x.Transactions)
                                                                                                      .Include(x => x.Budgets)
                                                                                                      .Include(x => x.PayStubs)
                                                                                                      .Where(x => x.Type == type)
                                                                                                      .ToListAsync();
        public async Task<List<Category>> GetUserCategoriesByIdWithDetailsAsync(int userId) => await _context.Categories
                                                                                              .Include(x => x.Tags)
                                                                                              .Include(x => x.Transactions)
                                                                                              .Include(x => x.Budgets)
                                                                                              .Include(x => x.PayStubs)
                                                                                              .Where(x => x.UserId == userId)
                                                                                              .ToListAsync();
        public async Task<Category?> GetUserCategoryByIdWithDetailsAsync(int id, int userId) => await _context.Categories
                                                                                          .Include(x => x.Tags)
                                                                                          .Include(x => x.Transactions)
                                                                                          .Include(x => x.Budgets)
                                                                                          .Include(x => x.PayStubs)
                                                                                          .SingleOrDefaultAsync(x => x.Id == id  && x.UserId == userId);
        public async Task<Category?> GetUserCategoryByNameWithDetailsAsync(string name, int userId) => await _context.Categories
                                                                                                .Include(x => x.Tags)
                                                                                                .Include(x => x.Transactions)
                                                                                                .Include(x => x.Budgets)
                                                                                                .Include(x => x.PayStubs)
                                                                                                .SingleOrDefaultAsync(x => x.Name == name && x.UserId == userId);
        public async Task<List<Category>> GetUserCategoriesByTypeWithDetailsAsync(TransactionType type, int userId) => await _context.Categories
                                                                                                               .Include(x => x.Tags)
                                                                                                               .Include(x => x.Transactions)
                                                                                                               .Include(x => x.Budgets)
                                                                                                               .Include(x => x.PayStubs)
                                                                                                               .Where(x => x.Type == type && x.UserId == userId)
                                                                                                               .ToListAsync();
        public async Task AddCategoryAsync(Category categoryToAdd) => await _context.Categories.AddAsync(categoryToAdd);
        public void UpdateCategoryAsync(Category categoryToUpdate) => _context.Categories.Update(categoryToUpdate);
        public void DeleteCategoryAsync(Category categoryToDelete) => _context.Categories.Remove(categoryToDelete);
      
        public async Task AddCategoryAndSaveAsync(Category categoryToAdd)
        {
            await _context.Categories.AddAsync(categoryToAdd);
            await _context.SaveChangesAsync();
        }
        
        public async Task UpdateCategoryAndSaveAsync(Category categoryToUpdate)
        {
            _context.Categories.Update(categoryToUpdate);
            await _context.SaveChangesAsync();
        }
         
        public async Task DeleteCategoryAndSaveAsync(Category categoryToDelete)
        {
            _context.Categories.Remove(categoryToDelete);
            await _context.SaveChangesAsync();
        }
    }
}
