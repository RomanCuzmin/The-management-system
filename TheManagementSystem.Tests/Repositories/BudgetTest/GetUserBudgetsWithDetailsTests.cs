using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.BudgetTest
{
    public class GetUserBudgetsWithDetailsTests : RepositoryTestBase
    {
        private readonly BudgetRepository _repository;

        public GetUserBudgetsWithDetailsTests() => _repository = new BudgetRepository(Context);

        [Theory]
        [InlineData(1, 4)]
        [InlineData(2, 4)]
        [InlineData(999, 0)]
        public async Task GetByUserId_ReturnsUserBudgetsWithCategoryLoaded(int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetsWithDetailsAsync(userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(userId, b.UserId);
                Assert.NotNull(b.Category);
            });
        }

        [Fact]
        public async Task GetByIdAndUserId_ReturnsOwnedBudgetWithCategoryLoaded()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetByIdWithDetailsAsync(id: 1, userId: 1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(1, result.UserId);
            Assert.NotNull(result.Category);
        }

        [Fact]
        public async Task GetByIdAndUserId_WhenBelongsToAnotherUser_ReturnsNull()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetByIdWithDetailsAsync(id: 1, userId: 2);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAndUserId_NonExisting_ReturnsNull()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetByIdWithDetailsAsync(id: 999, userId: 999);

            Assert.Null(result);
        }

        [Theory]
        [InlineData(1, 1, 2)]
        [InlineData(2, 1, 2)]
        [InlineData(3, 1, 0)]
        [InlineData(4, 1, 0)]
        [InlineData(1, 2, 0)]
        [InlineData(2, 2, 0)]
        [InlineData(3, 2, 2)]
        [InlineData(4, 2, 2)]
        public async Task GetByCategoryIdAndUserId_IntersectsFilters(int categoryId, int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetsByCategoryIdWithDetailsAsync(categoryId, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(categoryId, b.CategoryId);
                Assert.Equal(userId, b.UserId);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(100, 1, 2)]
        [InlineData(200, 1, 2)]
        [InlineData(100, 2, 2)]
        [InlineData(200, 2, 2)]
        [InlineData(999, 1, 0)]
        public async Task GetByPlannedAmountAndUserId_IntersectsFilters(decimal plannedAmount, int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetsByPlannedAmountWithDetailsAsync(plannedAmount, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(plannedAmount, b.PlannedAmount);
                Assert.Equal(userId, b.UserId);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(2025, 4, 17, 1, 2)]
        [InlineData(2025, 6, 17, 1, 2)]
        [InlineData(2025, 4, 17, 2, 2)]
        [InlineData(2025, 6, 17, 2, 2)]
        [InlineData(2024, 1, 1, 1, 0)]
        public async Task GetByStartDateAndUserId_IntersectsFilters(int year, int month, int day, int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var startDate = new DateOnly(year, month, day);

            var result = await _repository.GetUserBudgetsByStartDateWithDetailsAsync(startDate, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(startDate, b.StartDate);
                Assert.Equal(userId, b.UserId);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(2025, 5, 17, 1, 2)]
        [InlineData(2025, 6, 17, 1, 2)]
        [InlineData(2025, 5, 17, 2, 2)]
        [InlineData(2025, 6, 17, 2, 2)]
        [InlineData(2024, 1, 1, 1, 0)]
        public async Task GetByEndDateAndUserId_IntersectsFilters(int year, int month, int day, int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var endDate = new DateOnly(year, month, day);

            var result = await _repository.GetUserBudgetsByEndDateWithDetailsAsync(endDate, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(endDate, b.EndDate);
                Assert.Equal(userId, b.UserId);
                Assert.NotNull(b.Category);
            });
        }

        [Theory]
        [InlineData(2025, 4, 17, 2025, 5, 17, 1, 2)]
        [InlineData(2025, 6, 17, 2025, 6, 17, 1, 2)]
        [InlineData(2025, 4, 17, 2025, 5, 17, 2, 2)]
        [InlineData(2025, 6, 17, 2025, 6, 17, 2, 2)]
        public async Task GetByStartDateAndEndDateAndUserId_IntersectsFilters(
            int startYear, int startMonth, int startDay,
            int endYear, int endMonth, int endDay,
            int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);
            var startDate = new DateOnly(startYear, startMonth, startDay);
            var endDate = new DateOnly(endYear, endMonth, endDay);

            var result = await _repository.GetUserBudgetsByStartAndEndDateWithDetailsAsync(startDate, endDate, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(startDate, b.StartDate);
                Assert.Equal(endDate, b.EndDate);
                Assert.Equal(userId, b.UserId);
                Assert.NotNull(b.Category);
            });
        }
    }
}
