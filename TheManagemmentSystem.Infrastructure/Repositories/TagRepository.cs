using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly ApplicationDbContext _context;
        public TagRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public Task<List<Tag>> GetAllTagsAsync() => _context.Tags.ToListAsync();
        public Task<Tag?> GetTagByIdAsync(int id) => _context.Tags.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Tag>> GetTagsByCategoryIdAsync(int categoryId) => await _context.Tags.Where(x => x.CategoryId == categoryId).ToListAsync();
        public Task<List<Tag>> GetTagsByNameAsync(string name) => _context.Tags.Where(x => x.Name == name).ToListAsync();
        public async Task<List<Tag>> GetUserTagsAsync(int userId) => await _context.Tags.Where(x => x.UserId == userId).ToListAsync();
        public async Task<Tag?> GetUserTagByIdAsync(int id, int userId) => await _context.Tags.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Tag>> GetUserTagsByCategoryIdAsync(int categoryId, int userId) => await _context.Tags.Where(x => x.CategoryId == categoryId && x.UserId == userId).ToListAsync();
        public async Task<Tag?> GetUserTagByNameAsync(string name, int userId) => await _context.Tags.SingleOrDefaultAsync(x => x.Name == name && x.UserId == userId);
        public async Task<List<Tag>> GetAllTagsWithLoadDataAsync() => await _context.Tags
                                                                                    .Include(x => x.Category)
                                                                                    .Include(x => x.Transactions)
                                                                                    .ToListAsync();
        public async Task<Tag?> GetTagByIdWithLoadDataAsync(int id) => await _context.Tags
                                                                                     .Include(x => x.Category)
                                                                                     .Include(x => x.Transactions)
                                                                                     .SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Tag>> GetTagsByCategoryIdWithLoadDataAsync(int categoryId) => await _context.Tags
                                                                                                           .Include(x => x.Category)
                                                                                                           .Include(x => x.Transactions)
                                                                                                           .Where(x => x.CategoryId == categoryId)
                                                                                                           .ToListAsync();
        public async Task<List<Tag>> GetTagsByNameWithLoadDataAsync(string name) => await _context.Tags
                                                                                                  .Include(x => x.Category)
                                                                                                  .Include(x => x.Transactions)
                                                                                                  .Where(x => x.Name == name)
                                                                                                  .ToListAsync();
        public async Task<List<Tag>> GetUserTagsWithLoadDataAsync(int userId) => await _context.Tags
                                                                                               .Include(x => x.Category)
                                                                                               .Include(x => x.Transactions)
                                                                                               .Where(x => x.UserId == userId)
                                                                                               .ToListAsync();
        public async Task<Tag?> GetUserTagByIdWithLoadDataAsync(int id, int userId) => await _context.Tags
                                                                                                     .Include(x => x.Category)
                                                                                                     .Include(x => x.Transactions)
                                                                                                     .SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Tag>> GetUserTagsByCategoryIdWithLoadDataAsync(int categoryId, int userId) => await _context.Tags
                                                                                                                          .Include(x => x.Category)
                                                                                                                          .Include(x => x.Transactions)
                                                                                                                          .Where(x => x.CategoryId == categoryId && x.UserId == userId)
                                                                                                                          .ToListAsync();
        public async Task<Tag?> GetUserTagByNameWithLoadDataAsync(string name, int userId) => await _context.Tags
                                                                                                            .Include(x => x.Category)
                                                                                                            .Include(x => x.Transactions)
                                                                                                            .SingleOrDefaultAsync(x => x.Name == name && x.UserId == userId);
        public void AddTag(Tag tagToAdd) => _context.Tags.Add(tagToAdd);
        public void UpdateTag(Tag tagToUpdate) => _context.Tags.Update(tagToUpdate);
        public void DeleteTag(Tag tagToDelete) => _context.Tags.Remove(tagToDelete);
    }
}
