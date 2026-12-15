using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.AccountTests
{
    public class AccountCrudTests : RepositoryTestBase
    {
        private readonly AccountRepository _repository;

        public AccountCrudTests() => _repository = new AccountRepository(Context);

        [Fact]
        public async Task Add_AddsToContext_WithoutSaving()
        {
            await AccountSeedData.DefaultAsync(Context);
            var newAccount = AccountSeedData.CreateNewAccount();
            _repository.AddAccount(newAccount);
            var tracked = Context.ChangeTracker.Entries<Account>().SingleOrDefault(e => e.Entity.Id == newAccount.Id);
            var persisted = await Context.Accounts.AsNoTracking().SingleOrDefaultAsync(a => a.Id == newAccount.Id);
            Assert.NotNull(tracked);
            Assert.Equal(EntityState.Added, tracked.State);
            Assert.Null(persisted);
        }

        [Fact]
        public async Task Update_UpdatesInContext_WithoutSaving()
        {
            await AccountSeedData.DefaultAsync(Context);
            var account = (await Context.Accounts.FindAsync(1))!;
            account.Name = "updatedName";
            _repository.UpdateAccount(account);
            var tracked = Context.ChangeTracker.Entries<Account>().Single(e => e.Entity.Id == account.Id);
            var persisted = await Context.Accounts.AsNoTracking().SingleAsync(a => a.Id == account.Id);
            Assert.Equal(EntityState.Modified, tracked.State);
            Assert.Equal("account1", persisted.Name);
        }

        [Fact]
        public async Task Delete_RemovesFromContext_WithoutSaving()
        {
            await AccountSeedData.DefaultAsync(Context);
            var account = (await Context.Accounts.FindAsync(1))!;
            _repository.DeleteAccount(account);
            var tracked = Context.ChangeTracker.Entries<Account>().Single(e => e.Entity.Id == account.Id);
            Assert.Equal(EntityState.Deleted, tracked.State);
        }
    }
}
