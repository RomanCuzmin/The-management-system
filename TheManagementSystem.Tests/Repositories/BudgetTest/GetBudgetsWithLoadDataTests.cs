using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.BudgetTest
{
    public class GetBudgetsWithLoadDataTests : RepositoryTestBase
    {
        private readonly BudgetRepository _repository;

        public GetBudgetsWithLoadDataTests() => _repository = new BudgetRepository(Context);

        [Fact]
        public async Task GetAll_ReturnsBudgetsWithCategoryLoaded()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetAllBudgetsWithLoadDataAsync();

            Assert.Equal(8, result.Count);
            Assert.All(result, b => Assert.NotNull(b.Category));
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
        {
            var result = await _repository.GetAllBudgetsWithLoadDataAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetById_ReturnsBudgetWithCategoryLoaded()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetByIdWithLoadDataAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.NotNull(result.Category);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetByIdWithLoadDataAsync(999);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 2)]
        [InlineData(4, 2)]
        [InlineData(999, 0)]
        public async Task GetByCategoryId_ReturnsBudgetsWithCategoryLoaded(int categoryId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetsByCategoryIdWithLoadDataAsync(categoryId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(categoryId, b.CategoryId);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(100, 4)]
        [InlineData(200, 4)]
        [InlineData(999, 0)]
        public async Task GetByPlannedAmount_ReturnsBudgetsWithCategoryLoaded(decimal plannedAmount, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetsByPlannedAmountWithLoadDataAsync(plannedAmount);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(plannedAmount, b.PlannedAmount);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(2025, 4, 17, 4)]
        [InlineData(2025, 6, 17, 4)]
        [InlineData(2024, 1, 1, 0)]
        public async Task GetByStartDate_ReturnsBudgetsWithCategoryLoaded(int year, int month, int day, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var startDate = new DateOnly(year, month, day);

            var result = await _repository.GetBudgetsByStartDateWithLoadDataAsync(startDate);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(startDate, b.StartDate);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(2025, 5, 17, 4)]
        [InlineData(2025, 6, 17, 4)]
        [InlineData(2024, 1, 1, 0)]
        public async Task GetByEndDate_ReturnsBudgetsWithCategoryLoaded(int year, int month, int day, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var endDate = new DateOnly(year, month, day);

            var result = await _repository.GetBudgetsByEndDateWithLoadDataAsync(endDate);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(endDate, b.EndDate);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(2025, 4, 17, 2025, 5, 17, 4)]
        [InlineData(2025, 6, 17, 2025, 6, 17, 4)]
        [InlineData(2024, 1, 1, 2024, 1, 31, 0)]
        public async Task GetByStartAndEndDate_ReturnsBudgetsWithCategoryLoaded(
            int startYear, int startMonth, int startDay,
            int endYear, int endMonth, int endDay,
            int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var startDate = new DateOnly(startYear, startMonth, startDay);
            var endDate = new DateOnly(endYear, endMonth, endDay);

            var result = await _repository.GetBudgetsByStartAndEndDateWithLoadDataAsync(startDate, endDate);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(startDate, b.StartDate);
                Assert.Equal(endDate, b.EndDate);
                Assert.NotNull(b.Category);
            });
        }
    }
}
