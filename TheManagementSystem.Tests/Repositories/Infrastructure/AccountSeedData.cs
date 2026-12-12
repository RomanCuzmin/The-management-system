using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagemmentSystem.Infrastructure;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using Transaction = TheManagementSystem.Domain.Entities.Transaction;

namespace TheManagementSystem.Tests.Repositories.Infrastructure
{
    internal static class AccountSeedData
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

            var transactions1 = CreateTransactions(user1, startId: 1);
            var transactions2 = CreateTransactions(user2, startId: 4);

            var account1 = new Account
            {
                Id = 1,
                Name = "account1",
                InitialBalance = 0,
                Currency = Currency.RUB,
                Type = AccountType.BankAccount,
                Transactions = transactions1,
                UserId = user1.Id,
                User = user1
            };

            var account2 = new Account
            {
                Id = 2,
                Name = "account2",
                InitialBalance = 0,
                Currency = Currency.RUB,
                Type = AccountType.BankAccount,
                Transactions = transactions1,
                UserId = user1.Id,
                User = user1
            };

            var account3 = new Account
            {
                Id = 3,
                Name = "account3",
                InitialBalance = 0,
                Currency = Currency.USD,
                Type = AccountType.Cash,
                Transactions = transactions2,
                UserId = user2.Id,
                User = user2
            };

            await context.Users.AddRangeAsync(user1, user2);
            await context.Transactions.AddRangeAsync(transactions1);
            await context.Transactions.AddRangeAsync(transactions2);
            await context.Accounts.AddRangeAsync(account1, account2, account3);
            await context.SaveChangesAsync();
        }

        private static List<Transaction> CreateTransactions(User user, int startId) => new()
        {
            new Transaction { Id = startId,     Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 1, Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
            new Transaction { Id = startId + 2, Amount = 100, Date = DefaultDate, Description = "description", TransactionType = TransactionType.Transfer, UserId = user.Id, User = user },
        };

        public static Account CreateNewAccount(int id = 100, decimal initialBalance = 0m, Currency currency = Currency.USD, AccountType type = AccountType.Cash, int userId = 1)
        {
            return new Account
            {
                Id = id,
                Name = $"account{id}",
                InitialBalance = initialBalance,
                Currency = currency,
                Type = type,
                UserId = userId,
            };
        }
    }
}
