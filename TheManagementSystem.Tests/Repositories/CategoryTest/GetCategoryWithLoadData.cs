using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.CategoryTest
{
    public class GetCategoryWithLoadData : RepositoryTestBase
    {
        private readonly CategoryRepository _repository;

        public GetCategoryWithLoadData(CategoryRepository repository)
        {
            _repository = repository;
        }

        [Fact]
        public async Task GetAll_ReturnsCategoriesWithDataLoaded()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetAllCategoriesWithLoadDataAsync();

            Assert.Equal(4, result.Count);
            Assert.All(result, x => Assert.NotEmpty(x.Tags));
            Assert.All(result, x => Assert.NotEmpty(x.Budgets));
            Assert.All(result, x => Assert.NotEmpty(x.PayStubs));
            Assert.All(result, x => Assert.NotEmpty(x.Receipts));
            Assert.All(result, x => Assert.NotEmpty(x.Transactions));
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
        {
            var result = await _repository.GetAllCategoriesWithLoadDataAsync();

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        public async Task GetById_ReturnCategoryWithDataLoaded(int id)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoryByIdWithLoadDataAsync(id);

            Assert.Equal(id, result.Id);
            Assert.NotEmpty(result.Tags);
            Assert.NotEmpty(result.Budgets);
            Assert.NotEmpty(result.PayStubs);
            Assert.NotEmpty(result.Receipts);
            Assert.NotEmpty(result.Transactions);
        }

        [Fact]
        public async Task GetById_NonExistent_ReturnNull()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoryByIdWithLoadDataAsync(999);

            Assert.Null(result);
        }

        [Theory]
        [InlineData("incomeCategory", 2)]
        [InlineData("transferCategory", 2)]
        public async Task GetByName_ReturnsCategoriesWithDataLoaded(string name, int expectedCount)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByNameWithLoadDataAsync(name);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(name, x.Name));
            Assert.All(result, x => Assert.NotEmpty(x.Tags));
            Assert.All(result, x => Assert.NotEmpty(x.Budgets));
            Assert.All(result, x => Assert.NotEmpty(x.PayStubs));
            Assert.All(result, x => Assert.NotEmpty(x.Receipts));
            Assert.All(result, x => Assert.NotEmpty(x.Transactions));
        }

        [Fact]
        public async Task GetByName_NonExistent_ReturnsEmpty()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByNameWithLoadDataAsync("999");

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(TransactionType.Income, 2)]
        [InlineData(TransactionType.Transfer, 2)]
        public async Task GetByType_ReturnsCategoriesWithDataLoaded(TransactionType type, int expectedCount)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByTypeWithLoadDataAsync(type);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(type, x.Type));
            Assert.All(result, x => Assert.NotEmpty(x.Tags));
            Assert.All(result, x => Assert.NotEmpty(x.Budgets));
            Assert.All(result, x => Assert.NotEmpty(x.PayStubs));
            Assert.All(result, x => Assert.NotEmpty(x.Receipts));
            Assert.All(result, x => Assert.NotEmpty(x.Transactions));
        }

        [Fact]
        public async Task GetByType_NonExistent_ReturnsEmpty()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByTypeWithLoadDataAsync(TransactionType.Expense);

            Assert.Empty(result);
        }
    }
}