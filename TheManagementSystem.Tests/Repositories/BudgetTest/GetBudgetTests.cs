using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.BudgetTest
{
    public class GetBudgetTests: RepositoryTestBase
    {
        private readonly BudgetRepository _repository;

        public GetBudgetTests() => _repository = new BudgetRepository(Context);

        [Fact]
        public async Task GetAll_ReturnsAllBudgets()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetAllBudgetsAsync();

            Assert.Equal(8, result.Count);
        }

        [Fact]
        public async Task GetAll_WhenEmpty_ReturnsEmpty()
        {
            var result = await _repository.GetAllBudgetsAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsBudget()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNull()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetByIdAsync(999);

            Assert.Null(result);
        }

        // Каждая из 4 категорий имеет ровно 2 бюджета — проверяем, что фильтр не «слипается».
        [Theory]
        [InlineData(1, 2)]
        [InlineData(2, 2)]
        [InlineData(3, 2)]
        [InlineData(4, 2)]
        [InlineData(999, 0)]
        public async Task GetByCategoryId_ReturnsBudgetsOfRequestedCategory(int categoryId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetsByCategoryIdAsync(categoryId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b => Assert.Equal(categoryId, b.CategoryId));
        }

        [Theory]
        [InlineData(100, 4)]
        [InlineData(200, 4)]
        [InlineData(999, 0)]
        public async Task GetByPlannedAmount_ReturnsBudgetsWithRequestedAmount(decimal plannedAmount, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetBudgetsByPlannedAmountAsync(plannedAmount);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b => Assert.Equal(plannedAmount, b.PlannedAmount));
        }

        [Theory]
        [InlineData(2025, 4, 17, 4)]
        [InlineData(2025, 6, 17, 4)]
        [InlineData(2024, 1, 1, 0)]
        public async Task GetByStartDate_ReturnsBudgetsWithRequestedStartDate(int year, int month, int day, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var startDate = new DateOnly(year, month, day);

            var result = await _repository.GetBudgetsByStartDateAsync(startDate);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b => Assert.Equal(startDate, b.StartDate));
        }

        [Theory]
        [InlineData(2025, 5, 17, 4)]
        [InlineData(2025, 6, 17, 4)]
        [InlineData(2024, 1, 1, 0)]
        public async Task GetByEndDate_ReturnsBudgetsWithRequestedEndDate(int year, int month, int day, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var endDate = new DateOnly(year, month, day);

            var result = await _repository.GetBudgetsByEndDateAsync(endDate);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b => Assert.Equal(endDate, b.EndDate));
        }

        [Theory]
        [InlineData(2025, 4, 17, 2025, 5, 17, 4)]
        [InlineData(2025, 6, 17, 2025, 6, 17, 4)]
        [InlineData(2024, 1, 1, 2024, 1, 31, 0)]
        public async Task GetByStartAndEndDate_ReturnsBudgetsInRange(
            int startYear, int startMonth, int startDay,
            int endYear, int endMonth, int endDay,
            int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var startDate = new DateOnly(startYear, startMonth, startDay);
            var endDate = new DateOnly(endYear, endMonth, endDay);

            var result = await _repository.GetBudgetsByStartAndEndDateAsync(startDate, endDate);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(startDate, b.StartDate);
                Assert.Equal(endDate, b.EndDate);
            });
        }
    }
}
