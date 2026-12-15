using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Domain.Repositories;
using Transaction = TheManagementSystem.Domain.Entities.Transaction;

namespace TheManagemmentSystem.Infrastructure.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationDbContext _context;
        public TransactionRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<Transaction>> GetAllTransactionsAsync() => await _context.Transactions.ToListAsync();
        public async Task<Transaction?> GetTransactionByIdAsync(int id) => await _context.Transactions.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Transaction>> GetTransactionsByAccountIdAsync(int accountId) => await _context.Transactions.Where(x => x.AccountId == accountId).ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByCategoryIdAsync(int categoryId) => await _context.Transactions.Where(x => x.CategoryId == categoryId).ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByAmountAsync(decimal amount) => await _context.Transactions.Where(x =>x.Amount == amount).ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByDateAsync(DateOnly date) => await _context.Transactions.Where(x => x.Date == date).ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByTypeAsync(TransactionType type) => await _context.Transactions.Where(x => x.TransactionType == type).ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsAsync(int userId) => await _context.Transactions.Where(x => x.UserId == userId).ToListAsync();
        public async Task<Transaction?> GetUserTransactionByIdAsync(int id, int userId) => await _context.Transactions.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Transaction>> GetUserTransactionsByAccountIdAsync(int accountId, int userId) => await _context.Transactions.Where(x => x.AccountId == accountId && x.UserId == userId).ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsByCategoryIdAsync(int categoryId, int userId) => await _context.Transactions.Where(x => x.CategoryId == categoryId && x.UserId == userId).ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsByAmountAsync(decimal amount, int userId) => await _context.Transactions.Where(x => x.Amount ==  amount && x.UserId == userId).ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsByDateAsync(DateOnly date, int userId) => await _context.Transactions.Where(x => x.Date == date && x.UserId == userId).ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsByTypeAsync(TransactionType type, int userId) => await _context.Transactions.Where(x => x.TransactionType == type && x.UserId == userId).ToListAsync();
        public async Task<List<Transaction>> GetAllTransactionsWithLoadDataAsync() => await _context.Transactions
                                                                                                    .Include(x => x.User)
                                                                                                    .Include(x => x.ToUser)
                                                                                                    .Include(x => x.Account) 
                                                                                                    .Include(x => x.ToAccount)
                                                                                                    .Include (x => x.PayStubs)
                                                                                                    .ToListAsync();
        public async Task<Transaction?> GetTransactionByIdWithLoadDataAsync(int id) => await _context.Transactions
                                                                                                     .Include(x => x.User)
                                                                                                     .Include(x => x.ToUser)
                                                                                                     .Include(x => x.Account)
                                                                                                     .Include(x => x.PayStubs)
                                                                                                     .SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Transaction>> GetTransactionsByAccountIdWithLoadDataAsync(int accountId) => await _context.Transactions
                                                                                                                         .Include(x => x.User)
                                                                                                                         .Include(x => x.ToUser)
                                                                                                                         .Include(x => x.Account)
                                                                                                                         .Include(x => x.ToAccount)
                                                                                                                         .Include(x => x.PayStubs)
                                                                                                                         .Where(x => x.AccountId == accountId)
                                                                                                                         .ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByCategoryIdWithLoadDataAsync(int categoryId) => await _context.Transactions
                                                                                                                           .Include(x => x.User)
                                                                                                                           .Include(x => x.ToUser)
                                                                                                                           .Include(x => x.Account)
                                                                                                                           .Include(x => x.ToAccount)
                                                                                                                           .Include(x => x.PayStubs)
                                                                                                                           .Where(x => x.CategoryId == categoryId)
                                                                                                                           .ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByAmountWithLoadDataAsync(decimal amount) => await _context.Transactions
                                                                                                                       .Include(x => x.User)
                                                                                                                       .Include(x => x.ToUser)
                                                                                                                       .Include(x => x.Account)
                                                                                                                       .Include(x => x.ToAccount)
                                                                                                                       .Include(x => x.PayStubs)
                                                                                                                       .Where(x => x.Amount == amount)
                                                                                                                       .ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByDateWithLoadDataAsync(DateOnly date) => await _context.Transactions
                                                                                                                    .Include(x => x.User)
                                                                                                                    .Include(x => x.ToUser)
                                                                                                                    .Include(x => x.Account)
                                                                                                                    .Include(x => x.ToAccount)
                                                                                                                    .Include(x => x.PayStubs)
                                                                                                                    .Where(x => x.Date == date)
                                                                                                                    .ToListAsync();
        public async Task<List<Transaction>> GetTransactionsByTypeWithLoadDataAsync(TransactionType type) => await _context.Transactions
                                                                                                                           .Include(x => x.User)
                                                                                                                           .Include(x => x.ToUser)
                                                                                                                           .Include(x => x.Account)
                                                                                                                           .Include(x => x.ToAccount)
                                                                                                                           .Include(x => x.PayStubs)
                                                                                                                           .Where(x => x.TransactionType == type)
                                                                                                                           .ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsWithLoadDataAsync(int userId) => await _context.Transactions
                                                                                                               .Include(x => x.Account)
                                                                                                               .Include(x => x.ToAccount)
                                                                                                               .Include(x => x.PayStubs)
                                                                                                               .Where(x => x.UserId == userId)
                                                                                                               .ToListAsync();
        public async Task<Transaction?> GetUserTransactionByIdWithLoadDataAsync(int id, int userId) => await _context.Transactions
                                                                                                                     .Include(x => x.Account)
                                                                                                                     .Include(x => x.ToAccount)
                                                                                                                     .Include(x => x.PayStubs)
                                                                                                                     .SingleOrDefaultAsync(x => x.Id == id  && x.UserId == userId);
        public async Task<List<Transaction>> GetUserTransactionsByAccountIdWithLoadDataAsync(int accountId, int userId) => await _context.Transactions
                                                                                                                                         .Include(x => x.Account)
                                                                                                                                         .Include(x => x.ToAccount)
                                                                                                                                         .Include(x => x.PayStubs)
                                                                                                                                         .Where(x => x.AccountId == accountId && x.UserId == userId)
                                                                                                                                         .ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsByCategoryIdWithLoadDataAsync(int categoryId, int userId) => await _context.Transactions
                                                                                                                                           .Include(x => x.Account)
                                                                                                                                           .Include(x => x.ToAccount)
                                                                                                                                           .Include(x => x.PayStubs)
                                                                                                                                           .Where(x => x.CategoryId == categoryId && x.UserId == userId)
                                                                                                                                           .ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionByAmountWithLoadDataAsync(decimal amount, int userId) => await _context.Transactions
                                                                                                                                      .Include(x => x.Account)
                                                                                                                                      .Include(x => x.ToAccount)
                                                                                                                                      .Include(x => x.PayStubs)
                                                                                                                                      .Where(x => x.Amount == amount && x.UserId == userId)
                                                                                                                                      .ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsByDateWithLoadDataAsync(DateOnly date, int userId) => await _context.Transactions
                                                                                                                                    .Include(x => x.Account)
                                                                                                                                    .Include(x => x.ToAccount)
                                                                                                                                    .Include(x => x.PayStubs)
                                                                                                                                    .Where(x => x.Date == date && x.UserId == userId)
                                                                                                                                    .ToListAsync();
        public async Task<List<Transaction>> GetUserTransactionsByTypeWithLoadDataAsync(TransactionType type, int userId) => await _context.Transactions
                                                                                                                                           .Include(x => x.Account)
                                                                                                                                           .Include(x => x.ToAccount)
                                                                                                                                           .Include(x => x.PayStubs)
                                                                                                                                           .Where(x => x.TransactionType == type && x.UserId == userId)
                                                                                                                                           .ToListAsync();
        public void AddTransaction(Transaction transactionToAdd) => _context.Transactions.Add(transactionToAdd);
        public void UpdateTransaction(Transaction transactionToUpdate) => _context.Transactions.Update(transactionToUpdate);
        public void DeleteTransaction(Transaction transactionToDelete) => _context.Transactions.Remove(transactionToDelete);
    }
}
