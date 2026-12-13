using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.AccountTests
{
    public class GetUserAccountsTests : RepositoryTestBase
    {
        private readonly AccountRepository _repository;

        public GetUserAccountsTests() => _repository = new AccountRepository(Context);

        [Fact]
        public async Task GetByUserId_ReturnsOnlyUserAccounts()
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetUserAccountsAsync(userId: 1);
            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(1, a.UserId));
        }

        [Fact]
        public async Task GetByUserId_NonExistingUser_ReturnsEmpty()
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetUserAccountsAsync(userId :999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1,1)]
        [InlineData(2,1)]
        [InlineData(3,2)]
        public async Task GetByIdAndUserId_ReturnsOwnedAccount(int id, int userId)
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetUserAccountByIdAsync(id, userId);
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(1, result.UserId);
        }

        [Fact]
        public async Task GetByIdAndUserId_NonExisting_ReturnsNull()
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetUserAccountByIdAsync(id: 999, userId: 999);
            Assert.Null(result);
        }

        [Fact]
        public async Task GetByNameAndUserId_ReturnsOwnedAccount()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountByNameAsync(name: "account1", userId: 1);

            Assert.NotNull(result);
            Assert.Equal("account1", result.Name);
            Assert.Equal(1, result.UserId);
        }

        [Fact]
        public async Task GetByNameAndUserId_NonExisting_ReturnsNull()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountByNameAsync(name: "999", userId: 999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByTypeAndUserId_ReturnsOwnedAccountsOfType()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByTypeAsync(AccountType.BankAccount, userId: 1);

            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(AccountType.BankAccount, a.Type));
            Assert.All(result, a => Assert.Equal(1, a.UserId));
        }

        [Fact]
        public async Task GetByTypeAndUserId_NonExisting_ReturnsEmpty()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByTypeAsync(AccountType.Deposit, userId: 999);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByCurrencyAndUserId_ReturnsOwnedAccounts()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByCurrencyAsync(Currency.RUB, userId: 1);

            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(Currency.RUB, a.Currency));
            Assert.All(result, a => Assert.Equal(1, a.UserId));
        }

        [Fact]
        public async Task GetByCurrencyAndUserId_NonExisting_ReturnsEmpty()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByCurrencyAsync(Currency.BYN, userId: 999);

            Assert.Empty(result);
        }
    }
}
