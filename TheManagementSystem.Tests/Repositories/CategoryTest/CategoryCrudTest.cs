using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.CategoryTest
{
    public class CategoryCrudTest : RepositoryTestBase
    {
        private readonly CategoryRepository _repository;

        public CategoryCrudTest( CategoryRepository repository) => _repository = repository;

        [Fact]
        public async Task Add_AddsToContext_WithoutSaving()
        {
            await CategorySeedData.DefaultAsync(Context);
            var newCategory = CategorySeedData.CreateNewCategory();
            await _repository.AddCategoryAsync(newCategory);
            var tracked = Context.ChangeTracker.Entries<Category>().SingleOrDefault(e => e.Entity.Id == newCategory.Id);
            var persisted = await Context.Categories.AsNoTracking().SingleOrDefaultAsync(a => a.Id == newCategory.Id);
            Assert.NotNull(tracked);
            Assert.Equal(EntityState.Added, tracked.State);
            Assert.Null(persisted);
        }

        [Fact]
        public async Task Update_UpdatesInContext_WithoutSaving()
        {
            await CategorySeedData.DefaultAsync(Context);
            var category = await Context.Categories.FindAsync(1);
            category.Type = TransactionType.Expense;
            _repository.UpdateCategoryAsync(category);
            var tracked = Context.ChangeTracker.Entries<Category>().SingleOrDefault(e => e.Entity.Id == category.Id);
            var persisted = await Context.Categories.AsNoTracking().SingleOrDefaultAsync(a => a.Id == category.Id);
            Assert.Equal(EntityState.Modified, tracked.State);
            Assert.Equal(TransactionType.Income, persisted.Type);
        }

        [Fact]
        public async Task Delete_RemovesFromContext_WithoutSaving()
        {
            await CategorySeedData.DefaultAsync(Context);
            var category = await Context.Categories.FindAsync(1);
            _repository.DeleteCategoryAsync(category);
            var tracked = Context.ChangeTracker.Entries<Category>().SingleOrDefault(e => e.Entity.Id == category.Id);
            Assert.Equal(EntityState.Deleted, tracked.State);
        }


        [Fact]
        public async Task AddAndSave_PersistsCategory()
        {
            await CategorySeedData.DefaultAsync(Context);
            var newCategory = CategorySeedData.CreateNewCategory();
            var persisted = await Context.Categories.AsNoTracking().SingleOrDefaultAsync(a => a.Id == newCategory.Id);
            Assert.NotNull(persisted);
        }

        [Fact]
        public async Task UpdateAndSave_PersistsChanges()
        {
            await CategorySeedData.DefaultAsync(Context);
            var category = await Context.Categories.FindAsync(1);
            category.Type = TransactionType.Expense;
            await _repository.UpdateCategoryAndSaveAsync(category);
            var persisted = await Context.Categories.AsNoTracking().SingleOrDefaultAsync(a => a.Id == category.Id);
            Assert.Equal(TransactionType.Expense, persisted.Type);
        }

        [Fact]
        public async Task DeleteAndSave_RemovesFromDatabase()
        {
            await CategorySeedData.DefaultAsync(Context);
            var category = await Context.Categories.FindAsync(1);
            await _repository.DeleteCategoryAndSaveAsync(category);
            var persisted = await Context.Categories.AsNoTracking().SingleOrDefaultAsync(a => a.Id == category.Id);
            Assert.Null(persisted);
        }
    }
}
