using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.PayStubTest
{
    public class GetUserPayStubTest : RepositoryTestBase
    {
        private readonly PayStubRepository _repository;
        public GetUserPayStubTest(PayStubRepository repository) => _repository = repository;

        [Theory]
        [InlineData(1, 3)]
        [InlineData(2, 3)]
        public async Task GetByUserId_ReturnsOnlyUserPayStubs(int userId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByUserIdAsync(userId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(userId, x.UserId));
        }

        [Fact]
        public async Task GetByUserId_NonExistentUserId_ReturnsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByUserIdAsync(userId: 999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 1)]
        [InlineData(3, 1)]
        [InlineData(4, 2)]
        [InlineData(5, 2)]
        [InlineData(6, 2)]
        public async Task GetByUserIdAndId_ReturnsOnlyUserPayStubs(int id, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByIdAndUserIdAsync(id, userId);
            Assert.Equal(id, result.Id);
            Assert.Equal(userId, result.UserId);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        [InlineData(5, 1)]
        [InlineData(6, 1)]
        public async Task GetByIdAndUserId_WhenBelongsToAnotherUser_ReturnsNull(int id, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByIdAndUserIdAsync(id, userId);
            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 999)]
        [InlineData(2, 999)]
        [InlineData(3, 999)]
        [InlineData(4, 999)]
        [InlineData(5, 999)]
        [InlineData(6, 999)]
        [InlineData(999, 1)]
        [InlineData(999, 2)]
        public async Task GetByIdAndUserId_NonExistent_ReturnsNull(int id, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByIdAndUserIdAsync(id, userId);
            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 1, 2)]
        [InlineData(2, 1, 1)]
        [InlineData(3, 2, 2)]
        [InlineData(4 ,2, 1)]
        public async Task GetByUserIdAndAccountId_ReturnsOnlyUserPayStubs(int accountId, int userId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByAccountIdAndUserIdAsync(accountId, userId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(accountId, x.AccountId));
            Assert.All(result, x => Assert.Equal(userId, x.UserId));
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 1)]
        [InlineData(4, 1)]
        public async Task GetByAccountIdAndUserId_WhenBelongsToAnotherUser_ReturnsEmpty(int accountId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByAccountIdAndUserIdAsync(accountId, userId);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 999)]
        [InlineData(2, 999)]
        [InlineData(3, 999)]
        [InlineData(4, 999)]
        [InlineData(999, 1)]
        [InlineData(999, 2)]
        public async Task GetByAccountidAndUserId_NonExistent_ReturnsEmpty(int accountId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByAccountIdAndUserIdAsync(accountId, userId);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 1, 2)]
        [InlineData(2, 1, 1)]
        [InlineData(3, 2, 2)]
        [InlineData(4, 2, 1)]
        public async Task GetByUserIdAndTransactionId_ReturnsOnlyUserPayStubs(int transactionId, int userId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByTransactionIdAndUserIdAsync(transactionId, userId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(transactionId, x.TransactionId));
            Assert.All(result, x => Assert.Equal(userId, x.UserId));
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 1)]
        [InlineData(4, 1)]
        public async Task GetByTransactionIdAndUserId_WhenBelongsToAnotherUser_ReturnsEmpty(int transactionId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByTransactionIdAndUserIdAsync(transactionId, userId);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 999)]
        [InlineData(2, 999)]
        [InlineData(3, 999)]
        [InlineData(4, 999)]
        [InlineData(999, 1)]
        [InlineData(999, 2)]
        public async Task GetByTransactionIdAndUserId_NonExistent_ReturnsEmpty(int transactionId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByTransactionIdAndUserIdAsync(transactionId, userId);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 1, 2)]
        [InlineData(2, 1, 1)]
        [InlineData(3, 2, 2)]
        [InlineData(4, 2, 1)]
        public async Task GetByUserIdAndCategoryId_ReturnsOnlyUserPayStubs(int categoryId, int userId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByCategoryIdAndUserIdAsync(categoryId, userId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(categoryId, x.CategoryId));
            Assert.All(result, x => Assert.Equal(userId, x.UserId));
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 1)]
        [InlineData(4, 1)]
        public async Task GetByUserIdAndCategoryId_WhenBelongsToAnotherUser_ReturnsEmpty(int categoryId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByCategoryIdAndUserIdAsync(categoryId, userId);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 999)]
        [InlineData(2, 999)]
        [InlineData(3, 999)]
        [InlineData(4, 999)]
        [InlineData(999, 1)]
        [InlineData(999, 2)]
        public async Task GetByUserIdAndCategoryId_NonExistentId_ReturnsEmpty(int categoryId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByCategoryIdAndUserIdAsync(categoryId, userId);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 1, 2)]
        [InlineData(2, 1, 1)]
        [InlineData(3, 2, 2)]
        [InlineData(4, 2, 1)]
        public async Task GetByUserIdAndPlaseOfWorkId_ReturnsOnlyUserPayStubs(int plaseOfWorkId, int userId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByPlaceOfWorkIdAndUserIdAsync(plaseOfWorkId, userId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(plaseOfWorkId, x.CategoryId));
            Assert.All(result, x => Assert.Equal(userId, x.UserId));
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 1)]
        [InlineData(4, 1)]
        public async Task GetByUserIdAndPlaseOfWorkId_WhenBelongsToAnotherUser_ReturnsEmpty(int plaseOfWorkId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByPlaceOfWorkIdAndUserIdAsync(plaseOfWorkId, userId);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 999)]
        [InlineData(2, 999)]
        [InlineData(3, 999)]
        [InlineData(4, 999)]
        [InlineData(999, 1)]
        [InlineData(999, 2)]
        public async Task GetByUserIdAndPlaseOfWorkId_NonExistentId_ReturnsEmpty(int plaseOfWorkId, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByPlaceOfWorkIdAndUserIdAsync(plaseOfWorkId, userId);
            Assert.Empty(result);
        }
    }
}
