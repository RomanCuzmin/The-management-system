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
    public class GetCategoryTest : RepositoryTestBase
    {
        private readonly CategoryRepository _repository;

        public GetCategoryTest(CategoryRepository repository) => _repository = repository;

        [Fact]
        public async Task GetAll_ReturnsAllCategories()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetAllCategoriesAsync();

            Assert.Equal(4, result.Count);
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
        {
            var result = await _repository.GetAllCategoriesAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsCategory()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoryByIdAsync(1);

            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoryByIdAsync(999);

            Assert.Null(result);
        }

        [Theory]
        [InlineData("incomeCategory", 2)]
        [InlineData("transferCategory", 2)]
        public async Task GetByName_ExistingName_ReturnsCategories(string name, int expectedCount)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByNameAsync(name);
            
            Assert.Equal(expectedCount, result.Count);
        }

        [Fact]
        public async Task GetByName_NonExistingName_ReturnsEmpty()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByNameAsync("999");

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(TransactionType.Income, 2)]
        [InlineData(TransactionType.Transfer, 2)]
        public async Task GetByType_ExistingType_ReturnsCategories(TransactionType type, int expectedCount)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByTypeAsync(type);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(type, x.Type));
        }

        [Fact]
        public async Task GetByType_NonExistingType_ReturnsEmpty()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetCategoriesByTypeAsync(TransactionType.Expense);

            Assert.Empty(result);
        }
    }
}