using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagemmentSystem.Infrastructure;

namespace TheManagementSystem.Tests.Repositories.Infrastructure
{
    internal static class PaysStubSeedData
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

            var account1 = new Account
            {
                Id = 1,
                Name = "account1",
                InitialBalance = 0,
                Currency = Currency.RUB,
                Type = AccountType.BankAccount,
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
                UserId = user1.Id,
                User = user1
            };

            var account3 = new Account
            {
                Id = 2,
                Name = "account2",
                InitialBalance = 0,
                Currency = Currency.RUB,
                Type = AccountType.BankAccount,
                UserId = user2.Id,
                User = user2
            };

            var account4 = new Account
            {
                Id = 2,
                Name = "account2",
                InitialBalance = 0,
                Currency = Currency.RUB,
                Type = AccountType.BankAccount,
                UserId = user2.Id,
                User = user2
            };

            var category1 = new Category
            {
                Id = 1,
                Name = "incomeCategory",
                Type = TransactionType.Income,
                UserId = user2.Id,
                User = user2,
            };

            var category2 = new Category
            {
                Id = 2,
                Name = "trancferCategory",
                Type = TransactionType.Transfer,
                UserId = user2.Id,
                User = user2,
            };


            var category3 = new Category
            {
                Id = 2,
                Name = "trancferCategory",
                Type = TransactionType.Transfer,
                UserId = user2.Id,
                User = user2,
            };


            var category4 = new Category
            {
                Id = 2,
                Name = "trancferCategory",
                Type = TransactionType.Transfer,
                UserId = user2.Id,
                User = user2,
            };

            var transaction1 = new Transaction
            {
                Id = 1,
                Amount = 100,
                Date = DefaultDate,
                Description = "description",
                TransactionType = TransactionType.Income,
                UserId = user1.Id,
                User = user1
            };

            var transaction2 = new Transaction
            {
                Id = 2,
                Amount = 100,
                Date = DefaultDate,
                Description = "description",
                TransactionType = TransactionType.Income,
                UserId = user1.Id,
                User = user1
            };

            var transaction3 = new Transaction
            {
                Id = 2,
                Amount = 100,
                Date = DefaultDate,
                Description = "description",
                TransactionType = TransactionType.Income,
                UserId = user2.Id,
                User = user2
            };

            var transaction4 = new Transaction
            {
                Id = 2,
                Amount = 100,
                Date = DefaultDate,
                Description = "description",
                TransactionType = TransactionType.Income,
                UserId = user2.Id,
                User = user2
            };

            var plaseOfWork1 = new PlaceOfWork
            {
                Id = 1,
                Company = "company",
                Division = "division",
                Post = "post",
                ServiceNumber = "serviceNumber",
                UserId = user1.Id,
                User = user1
            };

            var plaseOfWork2 = new PlaceOfWork
            {
                Id = 2,
                Company = "company",
                Division = "division",
                Post = "post",
                ServiceNumber = "serviceNumber",
                UserId = user1.Id,
                User = user1
            };

            var plaseOfWork3 = new PlaceOfWork
            {
                Id = 2,
                Company = "company",
                Division = "division",
                Post = "post",
                ServiceNumber = "serviceNumber",
                UserId = user2.Id,
                User = user2
            };

            var plaseOfWork4 = new PlaceOfWork
            {
                Id = 2,
                Company = "company",
                Division = "division",
                Post = "post",
                ServiceNumber = "serviceNumber",
                UserId = user2.Id,
                User = user2
            };

            var workDays1 = CreateWorkDays(user1, startId: 1);
            var workDays2 = CreateWorkDays(user1, startId: 4);
            var workDays3 = CreateWorkDays(user2, startId: 7);
            var workDays4 = CreateWorkDays(user2, startId: 10);

            var payStub1 = new PayStub
            {
                Id = 1,
                BaseSalary = 38000,
                Bonus = 38000,
                OtherAccruals = 20000,
                IncomeTax = 13000,
                PensionContribution = 1000,
                OtherDeductions = 10000,
                UserId = user1.Id,
                User = user1,
                AccountId = account1.Id,
                Account = account1,
                CategoryId = category1.Id,
                Category = category1,
                TransactionId = transaction1.Id,
                Transaction = transaction1,
                PlaseOfWorkId = plaseOfWork1.Id,
                PlaseOfWork = plaseOfWork1,
                WorkDays = workDays1,
            };


            var payStub2 = new PayStub
            {
                Id = 2,
                BaseSalary = 38000,
                Bonus = 38000,
                OtherAccruals = 20000,
                IncomeTax = 13000,
                PensionContribution = 1000,
                OtherDeductions = 10000,
                UserId = user1.Id,
                User = user1,
                AccountId = account1.Id,
                Account = account1,
                CategoryId = category1.Id,
                Category = category1,
                TransactionId = transaction1.Id,
                Transaction = transaction1,
                PlaseOfWorkId = plaseOfWork1.Id,
                PlaseOfWork = plaseOfWork1,
                WorkDays = workDays1,
            };

            var payStub3 = new PayStub
            {
                Id = 3,
                BaseSalary = 38000,
                Bonus = 38000,
                OtherAccruals = 20000,
                IncomeTax = 13000,
                PensionContribution = 1000,
                OtherDeductions = 10000,
                UserId = user1.Id,
                User = user1,
                AccountId = account2.Id,
                Account = account2,
                CategoryId = category2.Id,
                Category = category2,
                TransactionId = transaction2.Id,
                Transaction = transaction2,
                PlaseOfWorkId = plaseOfWork2.Id,
                PlaseOfWork = plaseOfWork2,
                WorkDays = workDays2,
            };

            var payStub4 = new PayStub
            {
                Id = 4,
                BaseSalary = 38000,
                Bonus = 38000,
                OtherAccruals = 20000,
                IncomeTax = 13000,
                PensionContribution = 1000,
                OtherDeductions = 10000,
                UserId = user2.Id,
                User = user2,
                AccountId = account3.Id,
                Account = account3,
                CategoryId = category3.Id,
                Category = category3,
                TransactionId = transaction3.Id,
                Transaction = transaction3,
                PlaseOfWorkId = plaseOfWork3.Id,
                PlaseOfWork = plaseOfWork3,
                WorkDays = workDays3,
            };

            var payStub5 = new PayStub
            {
                Id = 5,
                BaseSalary = 38000,
                Bonus = 38000,
                OtherAccruals = 20000,
                IncomeTax = 13000,
                PensionContribution = 1000,
                OtherDeductions = 10000,
                UserId = user2.Id,
                User = user2,
                AccountId = account3.Id,
                Account = account3,
                CategoryId = category3.Id,
                Category = category3,
                TransactionId = transaction3.Id,
                Transaction = transaction3,
                PlaseOfWorkId = plaseOfWork3.Id,
                PlaseOfWork = plaseOfWork3,
                WorkDays = workDays3,
            };

            var payStub6 = new PayStub
            {
                Id = 5,
                BaseSalary = 38000,
                Bonus = 38000,
                OtherAccruals = 20000,
                IncomeTax = 13000,
                PensionContribution = 1000,
                OtherDeductions = 10000,
                UserId = user2.Id,
                User = user2,
                AccountId = account4.Id,
                Account = account4,
                CategoryId = category4.Id,
                Category = category4,
                TransactionId = transaction4.Id,
                Transaction = transaction4,
                PlaseOfWorkId = plaseOfWork4.Id,
                PlaseOfWork = plaseOfWork4,
                WorkDays = workDays4,
            };

            await context.Users.AddRangeAsync(user1, user2);
            await context.Accounts.AddRangeAsync(account1, account2, account3, account4);
            await context.Categories.AddRangeAsync(category1, category2, category3, category4);
            await context.Transactions.AddRangeAsync(transaction1, transaction2, transaction3, transaction4);
            await context.PlaceOfWorks.AddRangeAsync(plaseOfWork1, plaseOfWork2, plaseOfWork3, plaseOfWork4);
            await context.WorkDays.AddRangeAsync(workDays1);
            await context.WorkDays.AddRangeAsync(workDays2);
            await context.WorkDays.AddRangeAsync(workDays3);
            await context.WorkDays.AddRangeAsync(workDays4);
            await context.PayStubs.AddRangeAsync(payStub1, payStub2, payStub3, payStub4, payStub5, payStub6);
            await context.SaveChangesAsync();
        }

        private static List<WorkDay> CreateWorkDays(User user, int startId) => new()
        {
            new WorkDay { Id = startId , Date = DefaultDate,  HourlyRate = 320, TotalWorkHours = 9, BreakHours = 1, UserId = user.Id, User = user },
            new WorkDay { Id = startId +1, Date = DefaultDate.AddDays(1),  HourlyRate = 320, TotalWorkHours = 9, BreakHours = 1, UserId = user.Id, User = user },
            new WorkDay { Id = startId+ 2, Date = DefaultDate.AddDays(2),  HourlyRate = 320, TotalWorkHours = 9, BreakHours = 1, UserId = user.Id, User = user }
        };
    }
 }
//public int Id { get; set; }
//public decimal BaseSalary { get; set; }
//public decimal Bonus { get; set; }
//public decimal OtherAccruals { get; set; }
//public decimal TotalAccrued => BaseSalary + Bonus + OtherAccruals;
//public decimal IncomeTax { get; set; }
//public decimal PensionContribution { get; set; }
//public decimal OtherDeductions { get; set; }
//public decimal TotalDeducted => IncomeTax + PensionContribution + OtherDeductions;
//public decimal NetAmount => TotalAccrued - TotalDeducted;
//public int UserId { get; set; }
//public User User { get; set; }
//public int AccountId { get; set; }
//public Account Account { get; set; }
//public int CategoryId { get; set; }
//public Category Category { get; set; }
//public int TransactionId { get; set; }
//public Transaction Transaction { get; set; }
//public int PlaseOfWorkId { get; set; }
//public PlaceOfWork PlaseOfWork { get; set; }
//public ICollection<WorkDay> WorkDays { get; set; } = new List<WorkDay>();