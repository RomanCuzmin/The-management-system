using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.PersonalDataTest
{
    public class GetUserPersonalDataTest : RepositoryTestBase
    {
        private readonly PersonalDataRepository _repository;
        public GetUserPersonalDataTest(PersonalDataRepository repository) => _repository = repository ?? throw new ArgumentNullException(nameof(_repository));

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public async Task GetByUserId_ReturnsOnlyUserPersonalData(int userId)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByUserIdAsync(userId);
            Assert.Equal(userId, result.UserId);
        }

        [Fact]
        public async Task GetByUserId_NonExistentUserId_ReturnsEmpty()
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByUserIdAsync(999);
            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 2)]
        [InlineData(3, 3)]
        public async Task GetByUserIdAndId_ReturnsOnlyUserPersonalData(int id,  int userId)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByIdAndUserIdAsync(id, userId);
            Assert.Equal(id, result.Id);
            Assert.Equal(userId, result.UserId);
        }

        [Theory]
        [InlineData(1, 3)]
        [InlineData(2, 1)]
        [InlineData(3, 2)]
        public async Task GetByIdAndUserId_WhenBelongsToAnotherUser_ReturnsNull(int id, int userId)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByIdAndUserIdAsync(id, userId);
            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 999)]
        [InlineData(999, 1)]
        public async Task GetByIdAndUserId_NonExistent_ReturnsNull(int id, int userId)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByIdAndUserIdAsync(id, userId);
            Assert.Null(result);
        }
    }
}
//public Task<PersonalData?> GetPersonalDataByUserIdAsync(int userId);
//public Task<PersonalData?> GetPersonalDataByIdAndUserIdAsync(int id, int userId);
//public Task<PersonalData?> GetPersonalDataByNameAndUserIdAsync(string name, int userId);
//public Task<PersonalData?> GetPersonalDataBySurnameAndUserIdAsync(string surName, int userId);
//public Task<PersonalData?> GetPersonalDataByPatronymicAndUserIdAsync(string patronymic, int userId);