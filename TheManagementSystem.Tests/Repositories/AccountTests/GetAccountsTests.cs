using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.AccountTests
{
    public class GetAccountsTests : RepositoryTestBase
    {
        private readonly AccountRepository _repository;

        public GetAccountsTests() => _repository = new AccountRepository(Context);

        [Fact]
        public async Task GetAll_ReturnsAllAccounts()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAllAccountsAsync();

            Assert.Equal(3, result.Count);
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
        {
            var result = await _repository.GetAllAccountsAsync();

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public async Task GetById_ExistingId_ReturnsAccount(int id)
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAccountByIdAsync(id);

            Assert.NotNull(result);
            Assert.Equal(id, result.Id);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAccountByIdAsync(999);

            Assert.Null(result);
        }

        [Theory]
        [InlineData("account1")]
        [InlineData("account2")]
        [InlineData("account3")]
        public async Task GetByName_ExistingName_ReturnsMatchingAccounts(string name)
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAccountsByNameAsync("account1");

            Assert.Single(result);
            Assert.All(result, a => Assert.Equal("account1", a.Name));
        }

        [Fact]
        public async Task GetByName_NonExistingName_ReturnsEmpty()
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAccountsByNameAsync("999");

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(AccountType.BankAccount, 2)]
        [InlineData(AccountType.Cash, 1)]
        public async Task GetByType_ExistingType_ReturnsMatchingAccounts(AccountType type, int excpectedCount)
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAccountsByTypeAsync(type);

            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(type, x.Type));
        }

        [Theory]
        [InlineData(AccountType.CreditCard)]
        [InlineData(AccountType.Deposit)]
        [InlineData(AccountType.Investment)]
        public async Task GetByType_NonExistingType_ReturnsEmpty(AccountType type)
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAccountsByTypeAsync(AccountType.CreditCard);

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(Currency.RUB, 2)]
        [InlineData(Currency.USD, 1)]
        public async Task GetByCurrency_ExistingCurrency_ReturnsMatchingAccounts(Currency currency, int excpectedCount)
        {
            await AccountSeedData.DefaultAsync(Context);

            var result = await _repository.GetAccountsByCurrencyAsync(currency);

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
            var result = await _repository.GetAccountsByCurrencyAsync(currency);
            Assert.Empty(result);
        }
    }

}
