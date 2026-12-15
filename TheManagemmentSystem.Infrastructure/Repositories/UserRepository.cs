using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<User>> GetAllUsersAsync() => await _context.Users.ToListAsync();
        public async Task<User?> GetUserByIdAsync(int id) => await _context.Users.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<User?> GetUserByEmailAsync(string email) => await _context.Users.SingleOrDefaultAsync(x => x.Email == email);
        public async Task<User?> GetUserByEmailAndPasswordAsync(string email, string password) => await _context.Users.SingleOrDefaultAsync(x => x.Email == email && x.Password == password);
        public async Task<List<User>> GetUsersByNotificationTypeAsync(NotificationType notificationType) => await _context.Users.Where(x => x.NotificationType == notificationType).ToListAsync();
        public async Task<User?> GetUserByPhoneNumberAsync(string phoneNumber) => await _context.Users.SingleOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
        public async Task<List<User>> GetAllUsersWithLoadDataAsync() => await _context.Users
                                                                                      .Include(x => x.Accounts)
                                                                                      .Include(x => x.Budgets)
                                                                                      .Include(x => x.Categories)
                                                                                      .Include(x => x.PayStubs)
                                                                                      .Include(x => x.PersonalData)
                                                                                      .Include(x => x.PlaseOfWorks)
                                                                                      .Include(x => x.ReceiptItems)
                                                                                      .Include(x => x.Receipts)
                                                                                      .Include(x => x.Tags)
                                                                                      .Include(x => x.Transactions)
                                                                                      .Include(x => x.WorkDays)
                                                                                      .ToListAsync();
        public async Task<User?> GetUserByIdWithLoadDataAsync(int id) => await _context.Users
                                                                                       .Include(x => x.Accounts)
                                                                                       .Include(x => x.Budgets)
                                                                                       .Include(x => x.Categories)
                                                                                       .Include(x => x.PayStubs)
                                                                                       .Include(x => x.PersonalData)
                                                                                       .Include(x => x.PlaseOfWorks)
                                                                                       .Include(x => x.ReceiptItems)
                                                                                       .Include(x => x.Receipts)
                                                                                       .Include(x => x.Tags)
                                                                                       .Include(x => x.Transactions)
                                                                                       .Include(x => x.WorkDays)
                                                                                       .SingleOrDefaultAsync(x => x.Id == id);
        public async Task<User?> GetUserByEmailWithLoadDataAsync(string email) => await _context.Users
                                                                                                .Include(x => x.Accounts)
                                                                                                .Include(x => x.Budgets)
                                                                                                .Include(x => x.Categories)
                                                                                                .Include(x => x.PayStubs)
                                                                                                .Include(x => x.PersonalData)
                                                                                                .Include(x => x.PlaseOfWorks)
                                                                                                .Include(x => x.ReceiptItems)
                                                                                                .Include(x => x.Receipts)
                                                                                                .Include(x => x.Tags)
                                                                                                .Include(x => x.Transactions)
                                                                                                .Include(x => x.WorkDays)
                                                                                                .SingleOrDefaultAsync(x => x.Email == email);
        public async Task<User?> GetUserByEmailAndPasswordWithLoadDataAsync(string email, string password) => await _context.Users
                                                                                                                            .Include(x => x.Accounts)
                                                                                                                            .Include(x => x.Budgets)
                                                                                                                            .Include(x => x.Categories)
                                                                                                                            .Include(x => x.PayStubs)
                                                                                                                            .Include(x => x.PersonalData)
                                                                                                                            .Include(x => x.PlaseOfWorks)
                                                                                                                            .Include(x => x.ReceiptItems)
                                                                                                                            .Include(x => x.Receipts)
                                                                                                                            .Include(x => x.Tags)
                                                                                                                            .Include(x => x.Transactions)
                                                                                                                            .Include(x => x.WorkDays)
                                                                                                                            .SingleOrDefaultAsync(x => x.Email == email && x.Password == password);
        public async Task<User?> GetUserByPhoneNumberWithLoadDataAsync(string phoneNumber) => await _context.Users
                                                                                                            .Include(x => x.Accounts)
                                                                                                            .Include(x => x.Budgets)
                                                                                                            .Include(x => x.Categories)
                                                                                                            .Include(x => x.PayStubs)
                                                                                                            .Include(x => x.PersonalData)
                                                                                                            .Include(x => x.PlaseOfWorks)
                                                                                                            .Include(x => x.ReceiptItems)
                                                                                                            .Include(x => x.Receipts)
                                                                                                            .Include(x => x.Tags)
                                                                                                            .Include(x => x.Transactions)
                                                                                                            .Include(x => x.WorkDays)
                                                                                                            .SingleOrDefaultAsync(x => x.PhoneNumber == phoneNumber); 
        public async Task<List<User>> GetUsersByNotificationTypeWithoadDataAsync(NotificationType notificationType) => await _context.Users
                                                                                                                                     .Include(x => x.Accounts)
                                                                                                                                     .Include(x => x.Budgets)
                                                                                                                                     .Include(x => x.Categories)
                                                                                                                                     .Include(x => x.PayStubs)
                                                                                                                                     .Include(x => x.PersonalData)
                                                                                                                                     .Include(x => x.PlaseOfWorks)
                                                                                                                                     .Include(x => x.ReceiptItems)
                                                                                                                                     .Include(x => x.Receipts)
                                                                                                                                     .Include(x => x.Tags)
                                                                                                                                     .Include(x => x.Transactions)
                                                                                                                                     .Include(x => x.WorkDays)
                                                                                                                                     .Where(x => x.NotificationType == notificationType)
                                                                                                                                     .ToListAsync();
        public void AddUser(User userToAdd) => _context.Users.Add(userToAdd);
        public void UpdateUser(User userToUpdate) => _context.Users.Update(userToUpdate);
        public void DeleteUser(User userToDelete) => _context.Users.Remove(userToDelete);
    }
}
