using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagemmentSystem.Infrastructure;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using User = TheManagementSystem.Domain.Entities.User;

namespace TheManagementSystem.Tests.Repositories.Infrastructure
{
    internal static class CategorySeedData
    {
        private static readonly DateOnly DefaultDate = new(2025, 4, 17);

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

            var tags1 = CreateTags(user1, startId: 1);
            var tags2 = CreateTags(user1, startId: 4);
            var tags3 = CreateTags(user2, startId: 7);
            var tags4 = CreateTags(user2, startId: 10);
            var transactions1 = CreateTransactions(user1, startId: 1);
            var transactions2 = CreateTransactions(user1, startId: 4);
            var transactions3 = CreateTransactions(user2, startId: 7);
            var transaction4 = CreateTransactions(user2, startId: 10);
            var budget1 = CreateBudgets(user1, startId: 1);
            var budget2 = CreateBudgets(user1, startId: 4);
            var budget3 = CreateBudgets(user2, startId: 7);
            var budget4 = CreateBudgets(user2, startId: 10);
            var payStubs1 = CreatePayStubs(user1, startId: 1);
            var payStubs2 = CreatePayStubs(user1, startId: 4);
            var payStubs3 = CreatePayStubs(user2, startId: 7);
            var payStubs4 = CreatePayStubs(user2, startId: 10);
            var receipts1 = CreateReceipts(user1, startId: 1);
            var receipts2 = CreateReceipts(user1, startId: 4);
            var receipts3 = CreateReceipts(user2, startId: 7);
            var receipts4 = CreateReceipts(user2, startId: 10);

            var category1 = new Category
            {
                Id = 1,
                Name = "incomeCategory",
                Type = TransactionType.Income,
                UserId = user1.Id,
                User = user1,
                Tags = tags1,
                Transactions = transactions1,
                Budgets = budget1,
                PayStubs = payStubs1,
                Receipts = receipts1
            };

            var category2 = new Category
            {
                Id = 2,
                Name = "trancferCategory",
                Type = TransactionType.Transfer,
                UserId = user1.Id,
                User = user1,
                Tags = tags2,
                Transactions= transactions2,
                Budgets = budget2,
                PayStubs = payStubs2,
                Receipts = receipts2
            };

            var category3 = new Category
            {
                Id = 3,
                Name = "incomeCategory",
                Type = TransactionType.Income,
                UserId = user2.Id,
                User = user2,
                Tags = tags3,
                Transactions = transactions3,
                Budgets = budget3,
                PayStubs = payStubs3,
                Receipts = receipts3
            };

            var category4 = new Category
            {
                Id = 4,
                Name = "transferCategory",
                Type = TransactionType.Transfer,
                UserId = user2.Id,
                User = user2,
                Tags = tags4,
                Transactions = transaction4,
                Budgets = budget4,
                PayStubs= payStubs4,
                Receipts= receipts4
            };

            await context.Users.AddRangeAsync(user1, user2);
            await context.Tags.AddRangeAsync(tags1);
            await context.Tags.AddRangeAsync(tags2);
            await context.Tags.AddRangeAsync(tags3);
            await context.Tags.AddRangeAsync(tags4);
            await context.Transactions.AddRangeAsync(transactions1);
            await context.Transactions.AddRangeAsync(transactions2);
            await context.Transactions.AddRangeAsync(transactions3);
            await context.Transactions.AddRangeAsync(transaction4);
            await context.Budgets.AddRangeAsync(budget1);
            await context.Budgets.AddRangeAsync(budget2);
            await context.Budgets.AddRangeAsync(budget3);
            await context.Budgets.AddRangeAsync(budget4);
            await context.PayStubs.AddRangeAsync(payStubs1);
            await context.PayStubs.AddRangeAsync(payStubs2);
            await context.PayStubs.AddRangeAsync(payStubs3);
            await context.PayStubs.AddRangeAsync(payStubs4);
            await context.Receipts.AddRangeAsync(receipts1);
            await context.Receipts.AddRangeAsync(receipts2);
            await context.Receipts.AddRangeAsync(receipts3);
            await context.Receipts.AddRangeAsync(receipts4);
            await context.Categories.AddRangeAsync(category1, category2, category3, category4);
            await context.SaveChangesAsync();
        }

        private static List<Tag> CreateTags(User user, int startId) => new()
        {
            new Tag { Id = startId, Name = "name1", UserId = user.Id, User = user },
            new Tag { Id = startId + 1, Name = "name2", UserId = user.Id, User = user },
            new Tag { Id = startId + 2, Name = "name3", UserId = user.Id, User = user }
        };

        private static List<Transaction> CreateTransactions(User user, int startId) => new()
        {
            new Transaction { Id = startId, Amount = 100, Date = DefaultDate, Description = "description1", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 1, Amount = 100, Date = DefaultDate, Description = "description2", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 2, Amount = 200, Date = DefaultDate, Description = "description3", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
        };

        private static List<Budget> CreateBudgets( User user, int startId) => new()
        {
            new Budget { Id = startId, PlannedAmount = 100, StartDate = DefaultDate, EndDate = DefaultDate,  UserId = user.Id, User = user },
            new Budget { Id = startId + 1, PlannedAmount = 100, StartDate = DefaultDate, EndDate = DefaultDate, UserId = user.Id, User = user, },
            new Budget { Id = startId + 2, PlannedAmount = 100, StartDate = DefaultDate, EndDate = DefaultDate, UserId = user.Id, User = user }
        };

        private static List<PayStub> CreatePayStubs(User user, int startId) => new()
        {
            new PayStub { Id = startId, BaseSalary = 100, Bonus = 200, OtherAccruals = 300, IncomeTax = 400, PensionContribution = 500, OtherDeductions = 600, UserId = user.Id, User = user }, 
            new PayStub { Id = startId + 1, BaseSalary = 100, Bonus = 200, OtherAccruals = 300, IncomeTax = 400, PensionContribution = 500, OtherDeductions = 600, UserId = user.Id, User = user },
            new PayStub {Id = startId + 2, BaseSalary = 100, Bonus = 200, OtherAccruals = 300, IncomeTax = 400, PensionContribution = 500, OtherDeductions = 600, UserId = user.Id, User = user}
        };

        private static List<Receipt> CreateReceipts(User user, int startId) => new ()
        {
            new Receipt { Id = startId, Date = DefaultDate, StoreName = "storename1", TotalAmount = 100, PaymentMethod = PaymentMethod.Cash, Notes = "notes1", UserId = user.Id, User = user },
            new Receipt { Id = startId + 1, Date = DefaultDate, StoreName = "storename2", TotalAmount = 100, PaymentMethod = PaymentMethod.Cash, Notes = "notes2", UserId = user.Id, User = user },
            new Receipt { Id = startId + 2, Date = DefaultDate, StoreName = "storename3", TotalAmount = 100, PaymentMethod = PaymentMethod.Card, Notes = "notes3", UserId = user.Id, User = user }
        };

        public static Category CreateNewCategory(int id = 100, string name = "exspenseCategpry" ,TransactionType type = TransactionType.Expense)
        {
            return new Category
            {
                Id = id,
                Name = name,
                Type = type,
            };
        }
    }
}

