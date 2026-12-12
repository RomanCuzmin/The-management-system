using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.Infrastructure
{
    internal  static class BudgetSeedData
    {
        private  readonly static DateOnly _startDate1 = new DateOnly(2025, 4, 17);
        private readonly static DateOnly _endDate1 = new DateOnly(2025, 5, 17);
        private readonly static DateOnly _startDate2 = new DateOnly(2025, 6, 17);
        private readonly static DateOnly _endDate2 = new DateOnly(2025, 6, 17);

        public static async Task DefaultAsync(ApplicationDbContext context)
        {
            var user1 = new User
            {
                Id = 1,
                Email = "user1@email.com",
                Password = "password",
                PhoneNumber = "8920069697900",
                NotificationType = NotificationType.All
            };

            var user2 = new User
            {
                Id = 2,
                Email = "user2@email.com",
                Password = "password2",
                PhoneNumber = "892300797900",
                NotificationType = NotificationType.All
            };

            var category1 = new Category
            {
                Id = 1, 
                Name = "user1category1", 
                Type = TransactionType.Income, 
                UserId = user1.Id, 
                User = user1 
            };
            
            var category2 = new Category 
            { 
                Id = 2, 
                Name = "user1category2", 
                Type = TransactionType.Transfer, 
                UserId = user1.Id, 
                User = user1 
            };

            var category3 = new Category 
            {
                Id = 3, 
                Name = "user2category1",
                Type = TransactionType.Income,
                UserId = user2.Id, 
                User = user2 
            };

            var category4 = new Category
            {
                Id = 4,
                Name = "user2category2",
                Type = TransactionType.Transfer, 
                UserId = user2.Id, 
                User = user2 
            };

            var budget1 = new Budget { Id = 1, PlannedAmount = 100, StartDate = _startDate1, EndDate = _endDate1, UserId = user1.Id, User = user1, CategoryId = category1.Id, Category = category1 };
            var budget2 = new Budget { Id = 2, PlannedAmount = 100, StartDate = _startDate1, EndDate = _endDate1, UserId = user1.Id, User = user1, CategoryId = category1.Id, Category = category1 };
            var budget3 = new Budget { Id = 3, PlannedAmount = 200, StartDate = _startDate2, EndDate = _endDate2, UserId = user1.Id, User = user1, CategoryId = category2.Id, Category = category2 };
            var budget4 = new Budget { Id = 4, PlannedAmount = 200, StartDate = _startDate2, EndDate = _endDate2, UserId = user1.Id, User = user1, CategoryId = category2.Id, Category = category2 };
            var budget5 = new Budget { Id = 5, PlannedAmount = 100, StartDate = _startDate1, EndDate = _endDate1, UserId = user2.Id, User = user2, CategoryId = category3.Id, Category = category3 };
            var budget6 = new Budget { Id = 6, PlannedAmount = 100, StartDate = _startDate1, EndDate = _endDate1, UserId = user2.Id, User = user2, CategoryId = category3.Id, Category = category3 };
            var budget7 = new Budget { Id = 7, PlannedAmount = 200, StartDate = _startDate2, EndDate = _endDate2, UserId = user2.Id, User = user2, CategoryId = category4.Id, Category = category4 };
            var budget8 = new Budget { Id = 8, PlannedAmount = 200, StartDate = _startDate2, EndDate = _endDate2, UserId = user2.Id, User = user2, CategoryId = category4.Id, Category = category4 };
            await context.Users.AddRangeAsync(user1, user2);
            await context.Categories.AddRangeAsync(category1, category2, category3, category4);
            await context.Budgets.AddRangeAsync(budget1, budget2, budget3, budget4, budget5, budget6, budget7, budget8);
            await context.SaveChangesAsync();
        }

        public static Budget CreateNewBudget(int id = 100, decimal plannedAmount = 500m, DateOnly? startDate = null, DateOnly? endDate = null, int userId = 1, int categoryId = 1)
        {
            return new Budget
            {
                Id = id,
                PlannedAmount = plannedAmount,
                StartDate = startDate ?? new DateOnly(2025, 7, 1),
                EndDate = endDate ?? new DateOnly(2025, 7, 31),
                UserId = userId,
                CategoryId = categoryId,
            };
        }
    }
}
