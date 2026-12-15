using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.CategoryTest
{
    public class GetUserCategoryWithLoadData : RepositoryTestBase
    {
        private readonly CategoryRepository _repository;

        public GetUserCategoryWithLoadData(CategoryRepository repository) => _repository = repository;

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        public async Task GetByUserId_ReturnsUserCategoriesWithDataLoadad(int userId, int excpectedCount)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoriesByIdWithLoadDataAsync(userId);

            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(userId, x.UserId));
            Assert.All(result, x => Assert.NotEmpty(x.Tags));
            Assert.All(result, x => Assert.NotEmpty(x.Budgets));
            Assert.All(result, x => Assert.NotEmpty(x.PayStubs));
            Assert.All(result, x => Assert.NotEmpty(x.Receipts));
            Assert.All(result, x => Assert.NotEmpty(x.Transactions));
        }

        [Fact]
        public async Task GetByUserId_ReturnsEmpty()
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoriesAsync(999);

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 2)]
        public async Task GetByIdAndUserId_ReturnsOnlyUserCategoryWithLoadData(int id, int userId)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoryByIdAsync(id, userId);

            Assert.Equal(id, result.Id);
            Assert.Equal(userId, result.UserId);
            Assert.NotEmpty(result.Tags);
            Assert.NotEmpty(result.Budgets);
            Assert.NotEmpty(result.PayStubs);
            Assert.NotEmpty(result.Receipts);
            Assert.NotEmpty(result.Transactions);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 1)]
        [InlineData(4, 1)]
        public async Task GetByIdAndUserId_WhenBelongsToAnotherUser_ReturnsNull(int id, int userId)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoryByIdAsync(id, userId);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(999, 1)]
        [InlineData(999, 2)]
        [InlineData(1, 999)]
        [InlineData(2, 999)]
        [InlineData(3, 999)]
        [InlineData(4, 999)]
        public async Task GetByIdAndUserId_NonExistent_ReturnsNull(int id, int userId)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoryByIdAsync(id, userId);

            Assert.Null(result);
        }

        [Theory]
        [InlineData("incomeCategory", 1)]
        [InlineData("incomeCategory", 2)]
        [InlineData("transferCategory", 1)]
        [InlineData("transferCategory", 2)]
        public async Task GetByNameAndUserId_ReturnsOnlyUserCategoryWithLoadData(string name, int userId)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoriesByNameAsync(name, userId);

            Assert.Equal(name, result?.Name);
            Assert.Equal(userId, result?.UserId);
            Assert.NotEmpty(result.Tags);
            Assert.NotEmpty(result.Budgets);
            Assert.NotEmpty(result.PayStubs);
            Assert.NotEmpty(result.Receipts);
            Assert.NotEmpty(result.Transactions);
        }

        [Theory]
        [InlineData("999", 1)]
        [InlineData("999", 2)]
        [InlineData("incomeCategory", 999)]
        [InlineData("transferCategory", 999)]
        public async Task GetByNameAndUserId_NonExistent_ReturnsNull(string name, int userId)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoriesByNameAsync(name, userId);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(TransactionType.Income, 1, 1)]
        [InlineData(TransactionType.Transfer, 1, 1)]
        [InlineData(TransactionType.Income, 2, 1)]
        [InlineData(TransactionType.Transfer, 2, 1)]
        public async Task GetByTypeAndUserIdReturnsOnlyUserCategoryWithLoadData(TransactionType type, int userId, int expectedCount)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoriesByTypeAsync(type, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(type, x.Type));
            Assert.All(result, x => Assert.Equal(userId, x.UserId));
            Assert.All(result, x => Assert.NotEmpty(x.Tags));
            Assert.All(result, x => Assert.NotEmpty(x.Budgets));
            Assert.All(result, x => Assert.NotEmpty(x.PayStubs));
            Assert.All(result, x => Assert.NotEmpty(x.Receipts));
            Assert.All(result, x => Assert.NotEmpty(x.Transactions));
        }

        [Theory]
        [InlineData(TransactionType.Income, 999)]
        [InlineData(TransactionType.Transfer, 999)]
        [InlineData(TransactionType.Expense, 1)]
        public async Task GetByTypeAndUserId_NonExistent_ReturnsNull(TransactionType type, int userId)
        {
            await CategorySeedData.DefaultAsync(Context);

            var result = await _repository.GetUserCategoriesByTypeAsync(type, userId);

            Assert.Null(result);
        }

    }
}
