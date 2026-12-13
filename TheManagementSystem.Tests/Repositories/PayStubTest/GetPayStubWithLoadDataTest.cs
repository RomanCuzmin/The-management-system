using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.PayStubTest
{
    public class GetPayStubWithLoadDataTest : RepositoryTestBase
    {
        private readonly PayStubRepository _repository;
        public GetPayStubWithLoadDataTest(PayStubRepository repository) => _repository = repository;

        [Fact]
        public async Task GetAll_ReturnsPayStubsWithDataLoaded()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetAllPayStubsAsync();
            Assert.Equal(6, result.Count);
            Assert.All(result, x => Assert.NotNull(x.Account));
            Assert.All(result, x => Assert.NotNull(x.Transaction));
            Assert.All(result, x => Assert.NotNull(x.Category));
            Assert.All(result, x => Assert.NotNull(x.PlaseOfWork));
            Assert.All(result, x => Assert.NotEmpty(x.WorkDays));
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnEmpty()
        {
            var result = await _repository.GetAllPayStubsAsync();
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        [InlineData(6)]
        public async Task GetById_ExistingId_ReturnsPayStub(int id)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByIdWithDetailsAsync(id);
            Assert.NotNull(result.Account);
            Assert.NotNull(result.Transaction);
            Assert.NotNull(result.Category);
            Assert.NotNull(result.PlaseOfWork);
            Assert.NotEmpty(result.WorkDays);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByIdWithDetailsAsync(999);
            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByAccountId_ExistingAccountId_ReturnsPayStubsWithLoadData(int accountId, int expectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByAccountIdWithDetailsAsync(accountId);
            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(accountId, x.AccountId));
            Assert.All(result, x => Assert.NotNull(x.Account));
            Assert.All(result, x => Assert.NotNull(x.Transaction));
            Assert.All(result, x => Assert.NotNull(x.Category));
            Assert.All(result, x => Assert.NotNull(x.PlaseOfWork));
            Assert.All(result, x => Assert.NotEmpty(x.WorkDays));
        }

        [Fact]
        public async Task GetByAccountId_NonExistingAccountId_ReturnsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByAccountIdWithDetailsAsync(999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByTransactionId_ExistingTransactionId_ReturnPayStubsWithLoadData(int transactionId, int expectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByTransactionIdWithDetailsAsync(transactionId);
            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(transactionId, x.TransactionId));
            Assert.All(result, x => Assert.NotNull(x.Account));
            Assert.All(result, x => Assert.NotNull(x.Transaction));
            Assert.All(result, x => Assert.NotNull(x.Category));
            Assert.All(result, x => Assert.NotNull(x.PlaseOfWork));
            Assert.All(result, x => Assert.NotEmpty(x.WorkDays));
        }

        [Fact]
        public async Task GetByTransactionId_NonExistingTransactionId_RetunsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByTransactionIdWithDetailsAsync(999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByCategoryId_ExistingCategoryId_ReturnsPayStubsWithLoadData(int categoryId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByCategoryIdWithDetailsAsync(categoryId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(categoryId, x.CategoryId));
            Assert.All(result, x => Assert.NotNull(x.Account));
            Assert.All(result, x => Assert.NotNull(x.Transaction));
            Assert.All(result, x => Assert.NotNull(x.Category));
            Assert.All(result, x => Assert.NotNull(x.PlaseOfWork));
            Assert.All(result, x => Assert.NotEmpty(x.WorkDays));
        }

        [Fact]
        public async Task GetByCategoryId_NonExistingCategoryId_ReturnsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByCategoryIdWithDetailsAsync(999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByPlaseOfWorkId_ExistingPlaseOfWorkId_ReturnsPayStubsWithLoadData(int plaseOfWorkId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByPlaceOfWorkIdWithDetailsAsync(plaseOfWorkId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(plaseOfWorkId, x.PlaseOfWorkId));
            Assert.All(result, x => Assert.NotNull(x.Account));
            Assert.All(result, x => Assert.NotNull(x.Transaction));
            Assert.All(result, x => Assert.NotNull(x.Category));
            Assert.All(result, x => Assert.NotNull(x.PlaseOfWork));
            Assert.All(result, x => Assert.NotEmpty(x.WorkDays));
        }

        [Fact]
        public async Task GetByPlaseOfWorkId_NonExistingPlaseOfWorkId_ReturnsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByPlaceOfWorkIdWithDetailsAsync(999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 1)]
        [InlineData(3, 1)]
        [InlineData(4, 2)]
        [InlineData(5, 2)]
        [InlineData(6, 2)]
        public async Task GetByUserIdAndId_ReturnsOnlyUserPayStubsWithLoadData(int id, int userId)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByIdAndUserIdWithDetailsAsync(id, userId);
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
            var result = await _repository.GetPayStubByIdAndUserIdWithDetailsAsync(id, userId);
            Assert.Null(result);
        }
    }
}
