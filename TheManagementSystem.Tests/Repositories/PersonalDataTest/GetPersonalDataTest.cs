using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure.Repositories;

namespace TheManagementSystem.Tests.Repositories.PersonalDataTest
{
    public class GetPersonalDataTest : RepositoryTestBase
    {
        private readonly PersonalDataRepository _repository;
        public GetPersonalDataTest(PersonalDataRepository repository) => _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        [Fact]
        public async Task GetAll_ReturnsAllPersonalData()
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetAllPersonalDataAsync();
            Assert.Equal(3, result.Count);
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
        {
            var result = await _repository.GetAllPersonalDataAsync();
            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public async Task GetById_ExistingId_ReturnsPersonalData(int id)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByIdAsync(id);
            Assert.Equal(id, result.Id);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByIdAsync(999);
            Assert.Null(result);
        }

        [Theory]
        [InlineData("testName1")]
        [InlineData("testName2")]
        [InlineData("testName3")]
        public async Task GetByName_ExistingName_ReturnsPersonalData(string name)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByNameAsync(name);
            Assert.Single(result);
            Assert.All(result, x => Assert.Equal(name, x.Name));
        }

        [Fact]
        public async Task GetByName_NonExistingName_ReturnsEmpty()
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByNameAsync("999");
            Assert.Empty(result);
        }

        [Theory]
        [InlineData("testSurName1")]
        [InlineData("testSurName2")]
        [InlineData("testSurName3")]
        public async Task GetBySurName_ExistingSurName_ReturnsPersonalData(string surName)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataBySurNameAsync(surName);
            Assert.Single(result);
            Assert.All(result, x => Assert.Equal(surName, x.SurName));
        }

        [Fact]
        public async Task GetBySurName_NonExistingSurName_ReturnsEmpty()
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataBySurNameAsync("999");
            Assert.Empty(result);
        }

        [Theory]
        [InlineData("testPatronymic1")]
        [InlineData("testPatronymic2")]
        [InlineData("testPatronymic3")]
        public async Task GetByPatronymic_ExistingPatronymic_ReturnsPersonalData(string patronymic)
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByPatronymicAsync(patronymic);
            Assert.Single(result);
            Assert.All(result, x => Assert.Equal(patronymic, x.Patronymic));
        }

        [Fact]
        public async Task GetByPatronymic_NonExistingPatronymic_ReturnsEmpty()
        {
            await PersonalDataSeedData.DefaultAsync(Context);
            var result = await _repository.GetPersonalDataByPatronymicAsync("999");
            Assert.Empty(result);
        }
    }
}