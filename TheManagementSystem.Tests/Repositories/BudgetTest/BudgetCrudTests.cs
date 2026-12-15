using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.BudgetTest
{
    public class BudgetCrudTests : RepositoryTestBase
    {
        private readonly BudgetRepository _repository;

        public BudgetCrudTests() => _repository = new BudgetRepository(Context);

        [Fact]
        public async Task Add_AddsToContext_WithoutSaving()
        {
            await BudgetSeedData.DefaultAsync(Context);
            var newBudget = BudgetSeedData.CreateNewBudget();
            _repository.AddBudget(newBudget);
            var tracked = Context.ChangeTracker.Entries<Budget>().SingleOrDefault(e => e.Entity.Id == newBudget.Id);
            var persisted = await Context.Budgets.AsNoTracking().SingleOrDefaultAsync(b => b.Id == newBudget.Id);
            Assert.NotNull(tracked);
            Assert.Equal(EntityState.Added, tracked.State);
            Assert.Null(persisted);
        }

        [Fact]
        public async Task Update_UpdatesInContext_WithoutSaving()
        {
            await BudgetSeedData.DefaultAsync(Context);
            var budget = await Context.Budgets.FindAsync(1);
            budget.PlannedAmount = 9999m;
            _repository.UpdateBudget(budget);
            var tracked = Context.ChangeTracker.Entries<Budget>().Single(e => e.Entity.Id == budget.Id);
            var persisted = await Context.Budgets.AsNoTracking().SingleAsync(b => b.Id == budget.Id);
            Assert.Equal(EntityState.Modified, tracked.State);
            Assert.Equal(100m, persisted.PlannedAmount);
        }

        [Fact]
        public async Task Delete_RemovesFromContext_WithoutSaving()
        {
            await BudgetSeedData.DefaultAsync(Context);
            var budget = (await Context.Budgets.FindAsync(1))!;
            _repository.DeleteBudget(budget);
            var tracked = Context.ChangeTracker.Entries<Budget>().Single(e => e.Entity.Id == budget.Id);
            Assert.Equal(EntityState.Deleted, tracked.State);
        }
    }

}
