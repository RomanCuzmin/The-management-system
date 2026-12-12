using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.PayStubTest
{
    public class GetPayStubTest : RepositoryTestBase
    {
        private readonly PayStubRepository _repository;

        public GetPayStubTest(PayStubRepository repository) => _repository = repository;

        [Fact]
        public async Task GetAll_ReturnsAllPayStubs()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetAllPayStubsAsync();
            Assert.Equal(6, result.Count);
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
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
            var result = await _repository.GetPayStubByIdAsync(id);
            Assert.Equal(id, result.Id);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnNull()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubByIdAsync(999);
            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByAccountId_ExistingAccountId_ReturnsPayStubs(int accountId, int expectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByAccountIdAsync(accountId);
            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(accountId, x.AccountId)); 
        }

        [Fact]
        public async Task GetByAccountId_NonExistingAccountId_ReturnsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByAccountIdAsync(999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByTransactionId_ExistingTransactionId_ReturnPayStubs(int transactionId, int expectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByTransactionIdAsync(transactionId);
            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(transactionId, x.TransactionId));
        }

        [Fact]
        public async Task GetByTransactionId_NonExistingTransactionId_RetunsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByTransactionIdAsync(999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByCategoryId_ExistingCategoryId_ReturnsPayStubs(int categoryId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByCategoryIdAsync(categoryId);
            Assert.Equal(excpectedCount, result.Count);
            Assert.All(result, x => Assert.Equal(categoryId, x.CategoryId));
        }

        [Fact]
        public async Task GetByCategoryId_NonExistingCategoryId_ReturnsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByCategoryIdAsync(999);
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        [InlineData(4, 1)]
        public async Task GetByPlaseOfWorkId_ExistingPlaseOfWorkId_ReturnsPayStubs(int plaseOfWorkId, int excpectedCount)
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByPlaceOfWorkIdAsync(plaseOfWorkId);
            Assert.Equal(excpectedCount,result.Count);
            Assert.All(result, x=> Assert.Equal(plaseOfWorkId, x.PlaseOfWorkId));
        }

        [Fact]
        public async Task GetByPlaseOfWorkId_NonExistingPlaseOfWorkId_ReturnsEmpty()
        {
            await PaysStubSeedData.DefaultAsync(Context);
            var result = await _repository.GetPayStubsByPlaceOfWorkIdAsync(999);
            Assert.Empty(result)
        }
        //public Task<List<PayStub>> GetAllPayStubsAsync();
        //public Task<PayStub?> GetPayStubByIdAsync(int id);
        //public Task<List<PayStub>> GetPayStubsByAccountIdAsync(int accountId);
        //public Task<List<PayStub>> GetPayStubsByTransactionIdAsync(int transactionId);
        //public Task<List<PayStub>> GetPayStubsByCategoryIdAsync(int categoryId);
        //public Task<List<PayStub>> GetPayStubsByPlaceOfWorkIdAsync(int plaseOfWorkId);
    }
}
