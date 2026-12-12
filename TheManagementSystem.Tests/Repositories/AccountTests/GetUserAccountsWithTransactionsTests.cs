using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.AccountTests
{
    public class GetUserAccountsWithTransactionsTests : RepositoryTestBase
    {
        private readonly AccountRepository _repository;

        public GetUserAccountsWithTransactionsTests() => _repository = new AccountRepository(Context);

        [Fact]
        public async Task GetByUserId_ReturnsAccountsWithTransactions()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsWithTransactionsAsync(1);

            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(1, a.UserId));
            Assert.All(result, a => Assert.NotEmpty(a.Transactions));
        }

        [Fact]
        public async Task GetByUserId_NonExistingUser_ReturnsEmpty()
        {
            var result = await _repository.GetUserAccountsWithTransactionsAsync(999);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByIdAndUserId_ReturnsOwnedAccountWithTransactions()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountByIdWithTransactionsAsync(id: 1, userId: 1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(1, result.UserId);
            Assert.NotEmpty(result.Transactions);
        }

        [Fact]
        public async Task GetByIdAndUserId_NonExisting_ReturnsNull()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountByIdWithTransactionsAsync(id: 999, userId: 999);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByNameAndUserId_ReturnsOwnedAccountWithTransactions()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountByNameWithTransactionsAsync(userId: 1, name: "account1");

            Assert.NotNull(result);
            Assert.Equal("account1", result.Name);
            Assert.Equal(1, result.UserId);
            Assert.NotEmpty(result.Transactions);
        }

        [Fact]
        public async Task GetByNameAndUserId_NonExisting_ReturnsNull()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountByNameWithTransactionsAsync(userId: 999, name: "999");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByTypeAndUserId_ReturnsOwnedAccountsWithTransactions()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByTypeWithTransactionsAsync(userId: 1, type: AccountType.BankAccount);

            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(1, a.UserId));
            Assert.All(result, a => Assert.Equal(AccountType.BankAccount, a.Type));
            Assert.All(result, a => Assert.NotEmpty(a.Transactions));
        }

        [Fact]
        public async Task GetByTypeAndUserId_NonExisting_ReturnsEmpty()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByTypeWithTransactionsAsync(userId: 999, type: AccountType.Deposit);

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetByCurrencyAndUserId_ReturnsOwnedAccountsWithTransactions()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByCurrencyWithTransactionsAsync(userId: 1, currency: Currency.RUB);

            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(1, a.UserId));
            Assert.All(result, a => Assert.Equal(Currency.RUB, a.Currency));
            Assert.All(result, a => Assert.NotEmpty(a.Transactions));
        }

        [Fact]
        public async Task GetByCurrencyAndUserId_NonExisting_ReturnsEmpty()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserAccountsByCurrencyWithTransactionsAsync(userId: 999, currency: Currency.BYN);

            Assert.Empty(result);
        }
    }
}
