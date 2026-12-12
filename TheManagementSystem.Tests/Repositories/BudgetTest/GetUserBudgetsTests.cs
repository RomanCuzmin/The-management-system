using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Tests.Repositories.Infrastructure;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.BudgetTest
{
    public class GetUserBudgetsTests : RepositoryTestBase
    {
        private readonly BudgetRepository _repository;

        public GetUserBudgetsTests() => _repository = new BudgetRepository(Context);

        [Theory]
        [InlineData(1, 4)]
        [InlineData(2, 4)]
        [InlineData(999, 0)]
        public async Task GetByUserId_ReturnsOnlyUserBudgets(int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetsAsync(userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b => Assert.Equal(userId, b.UserId));
        }

        [Fact]
        public async Task GetByIdAndUserId_ReturnsOwnedBudget()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetByIdAsync(id: 1, userId: 1);

            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal(1, result.UserId);
        }

        [Fact]
        public async Task GetByIdAndUserId_WhenBelongsToAnotherUser_ReturnsNull()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetByIdAsync(id: 1, userId: 2);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAndUserId_NonExisting_ReturnsNull()
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetByIdAsync(id: 999, userId: 999);

            Assert.Null(result);
        }

        // cat1, cat2 — user1; cat3, cat4 — user2. Перекрёстные пары должны давать 0.
        [Theory]
        [InlineData(1, 1, 2)]   // user1 + своя cat1
        [InlineData(2, 1, 2)]   // user1 + своя cat2
        [InlineData(3, 1, 0)]   // user1 + чужая cat3
        [InlineData(4, 1, 0)]
        [InlineData(1, 2, 0)]   // user2 + чужая cat1
        [InlineData(2, 2, 0)]
        [InlineData(3, 2, 2)]   // user2 + своя cat3
        [InlineData(4, 2, 2)]
        public async Task GetByCategoryIdAndUserId_IntersectsFilters(int categoryId, int userId, int expectedCount)
        {
            await BudgetSeedData.DefaultAsync(Context);

            var result = await _repository.GetUserBudgetsByCategoryIdAsync(categoryId, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(categoryId, b.CategoryId);
                Assert.Equal(userId, b.UserId);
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

            var result = await _repository.GetUserBudgetsByPlannedAmountAsync(plannedAmount, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(plannedAmount, b.PlannedAmount);
                Assert.Equal(userId, b.UserId);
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

            var result = await _repository.GetUserBudgetsByStartDateAsync(startDate, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(startDate, b.StartDate);
                Assert.Equal(userId, b.UserId);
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

            var result = await _repository.GetUserBudgetsByEndDateAsync(endDate, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(endDate, b.EndDate);
                Assert.Equal(userId, b.UserId);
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

            var result = await _repository.GetUserBudgetsByStartDateAndEndDateAsync(startDate, endDate, userId);

            Assert.Equal(expectedCount, result.Count);
            Assert.All(result, b =>
            {
                Assert.Equal(startDate, b.StartDate);
                Assert.Equal(endDate, b.EndDate);
                Assert.Equal(userId, b.UserId);
            });
        }
    }
}
