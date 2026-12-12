using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.AccountTests
{
    public class GetAccountsWithTransactionsTests : RepositoryTestBase
    {
        private readonly AccountRepository _repository;

        public GetAccountsWithTransactionsTests() => _repository = new AccountRepository(Context);

        [Fact]
        public async Task GetAll_ReturnsAccountsWithTransactions()
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAllAccountsWithTransactionsAsync();
            Assert.Equal(3, result.Count);
            Assert.All(result, a => Assert.NotEmpty(a.Transactions));
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
        {
            var result = await _repository.GetAllAccountsWithTransactionsAsync();
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public async Task GetById_ReturnsAccountWithTransactions(int id)
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountByIdWithTransactionsAsync(id);
            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
            Assert.NotEmpty(result.Transactions);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountByIdWithTransactionsAsync(999);
            Assert.Null(result);
        }

        [Theory]
        [InlineData("account1")]
        [InlineData("account2")]
        [InlineData("account3")]
        public async Task GetByName_ReturnsAccountsWithTransactions(string name)
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountsByNameWithTransactionsAsync(name);
            Assert.Single(result);
            Assert.All(result, x => Assert.Equal(name, x.Name));
            Assert.All(result, x => Assert.NotEmpty(x.Transactions));
        }

        [Fact]
        public async Task GetByName_NonExistingName_ReturnsEmpty()
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountsByNameWithTransactionsAsync("999");
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(AccountType.BankAccount, 2)]
        [InlineData(AccountType.Cash, 1)]
        public async Task GetByType_ReturnsAccountsWithTransactions(AccountType type, int excpectedCount)
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountsByTypeWithTransactionsAsync(AccountType.BankAccount);
            Assert.Equal(2, result.Count);
            Assert.All(result, a => Assert.Equal(AccountType.BankAccount, a.Type));
            Assert.All(result, a => Assert.NotEmpty(a.Transactions));
        }

        [Theory]
        [InlineData(AccountType.CreditCard)]
        [InlineData(AccountType.Deposit)]
        [InlineData(AccountType.Investment)]
        public async Task GetByType_NonExistingType_ReturnsEmpty(AccountType type)
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountsByTypeWithTransactionsAsync(AccountType.Investment);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(Currency.RUB, 2)]
        [InlineData(Currency.USD, 1)]
        public async Task GetByCurrency_ReturnsAccountsWithTransactions(Currency currency, int excpectedCount)
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountsByCurrencyWithTransactionsAsync(currency);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(currency, x.Currency));
        }

        [Theory]
        [InlineData(Currency.BYN)]
        [InlineData(Currency.CNY)]
        [InlineData(Currency.EUR)]
        public async Task GetByCurrency_NonExistingCurrency_ReturnsEmpty(Currency currency)
        {
            await AccountSeedData.DefaultAsync(Context);
            var result = await _repository.GetAccountsByCurrencyWithTransactionsAsync(currency);
            Assert.Empty(result);
        }
    }
}