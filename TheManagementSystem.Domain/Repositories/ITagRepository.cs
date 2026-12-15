using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;

namespace TheManagementSystem.Domain.Repositories
{
    public interface ITagRepository
    {
        public Task<List<Tag>> GetAllTagsAsync();
        public Task<Tag?> GetTagByIdAsync(int id);
        public Task<List<Tag>> GetTagsByCategoryIdAsync(int categoryId);
        public Task<List<Tag>> GetTagsByNameAsync(string name);
        public Task<List<Tag>> GetUserTagsAsync(int userId);
        public Task<Tag?> GetUserTagByIdAsync(int id, int userId);
        public Task<List<Tag>> GetUserTagsByCategoryIdAsync(int categoryId, int userId);
        public Task<Tag?> GetUserTagByNameAsync(string name, int userId);
        public Task<List<Tag>> GetAllTagsWithLoadDataAsync();
        public Task<Tag?> GetTagByIdWithLoadDataAsync(int id);
        public Task<List<Tag>> GetTagsByCategoryIdWithLoadDataAsync(int categoryId);
        public Task<List<Tag>> GetTagsByNameWithLoadDataAsync(string name);
        public Task<List<Tag>> GetUserTagsWithLoadDataAsync(int userId);
        public Task<Tag?> GetUserTagByIdWithLoadDataAsync(int id, int userId);
        public Task<List<Tag>> GetUserTagsByCategoryIdWithLoadDataAsync(int categoryId, int userId);
        public Task<Tag?> GetUserTagByNameWithLoadDataAsync(string name, int userId);
        public void AddTag(Tag tagToAdd);
        public void UpdateTag(Tag tagToUpdate);
        public void DeleteTag(Tag tagToDelete);
    }
}

