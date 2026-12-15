using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.PayStubTest
{
    public class PayStubCrudTest : RepositoryTestBase
    {
        private readonly PayStubRepository _repository;
        public PayStubCrudTest(PayStubRepository repository) => _repository = repository;

        [Fact]
        public async Task Add_AddsToContext_WithoutSaving()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var newPayStub = PaysStubSeedData.CreateNewPayStub();
            _repository.AddPayStub(newPayStub);
            var tracked = Context.ChangeTracker.Entries<PayStub>().SingleOrDefault(e => e.Entity.Id == newPayStub.Id);
            var persisted = await Context.PayStubs.AsNoTracking().SingleOrDefaultAsync(a => a.Id == newPayStub.Id);
            Assert.NotNull(tracked);
            Assert.Equal(EntityState.Added, tracked.State);
            Assert.Null(persisted);
        }

        [Fact]
        public async Task Update_UpdatesInContext_WithoutSaving()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var payStub = await Context.PayStubs.FindAsync(1);
            payStub.BaseSalary = 100;
            var tracked = Context.ChangeTracker.Entries<PayStub>().SingleOrDefault(e => e.Entity.Id == payStub.Id);
            var persisted = await Context.PayStubs.AsNoTracking().SingleOrDefaultAsync(a => a.Id == payStub.Id);
            Assert.Equal(EntityState.Modified, tracked.State);
            Assert.Equal(38000, persisted.BaseSalary);
        }

        [Fact]
        public async Task Delete_RemovesFromContext_WithoutSaving()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var payStub = await Context.PayStubs.FindAsync(1);
            _repository.DeletePayStub(payStub);
            var tracked = Context.ChangeTracker.Entries<PayStub>().SingleOrDefault(e => e.Entity.Id == payStub.Id);
            Assert.Equal(EntityState.Deleted, tracked.State);
        }
    }
}
