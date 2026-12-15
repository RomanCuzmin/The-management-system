using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using Transaction = TheManagementSystem.Domain.Entities.Transaction;

namespace TheManagementSystem.Domain.Repositories
{
    public interface ITransactionRepository
    {
        public Task<List<Transaction>> GetAllTransactionsAsync();
        public Task<Transaction?> GetTransactionByIdAsync(int id);
        public Task<List<Transaction>> GetTransactionsByAccountIdAsync(int accountId);
        public Task<List<Transaction>> GetTransactionsByCategoryIdAsync(int categoryId);
        public Task<List<Transaction>> GetTransactionsByAmountAsync(decimal  amount);
        public Task<List<Transaction>> GetTransactionsByDateAsync(DateOnly date);
        public Task<List<Transaction>> GetTransactionsByTypeAsync(TransactionType type);
        public Task<List<Transaction>> GetUserTransactionsAsync(int userId);
        public Task<Transaction?> GetUserTransactionByIdAsync(int id, int userId);
        public Task<List<Transaction>> GetUserTransactionsByAccountIdAsync(int accountId, int userId);
        public Task<List<Transaction>> GetUserTransactionsByCategoryIdAsync(int categoryId, int userId);
        public Task<List<Transaction>> GetUserTransactionsByAmountAsync(decimal amount, int userId);
        public Task<List<Transaction>> GetUserTransactionsByDateAsync(DateOnly date, int userId);
        public Task<List<Transaction>> GetUserTransactionsByTypeAsync(TransactionType type, int userId);
        public Task<List<Transaction>> GetAllTransactionsWithLoadDataAsync();
        public Task<Transaction?> GetTransactionByIdWithLoadDataAsync(int id);
        public Task<List<Transaction>> GetTransactionsByAccountIdWithLoadDataAsync(int accountId);
        public Task<List<Transaction>> GetTransactionsByCategoryIdWithLoadDataAsync(int categoryId);
        public Task<List<Transaction>> GetTransactionsByAmountWithLoadDataAsync(decimal amount);
        public Task<List<Transaction>> GetTransactionsByDateWithLoadDataAsync(DateOnly date);
        public Task<List<Transaction>> GetTransactionsByTypeWithLoadDataAsync(TransactionType type);
        public Task<List<Transaction>> GetUserTransactionsWithLoadDataAsync(int userId);
        public Task<Transaction?> GetUserTransactionByIdWithLoadDataAsync(int id, int userId);
        public Task<List<Transaction>> GetUserTransactionsByAccountIdWithLoadDataAsync(int accountId, int userId);
        public Task<List<Transaction>> GetUserTransactionsByCategoryIdWithLoadDataAsync(int categoryId, int userId);
        public Task<List<Transaction>> GetUserTransactionByAmountWithLoadDataAsync(decimal amount, int userId);
        public Task<List<Transaction>> GetUserTransactionsByDateWithLoadDataAsync(DateOnly date, int userId);
        public Task<List<Transaction>> GetUserTransactionsByTypeWithLoadDataAsync(TransactionType type, int userId);
        public void AddTransaction(Transaction transactionToAdd);
        public void UpdateTransaction(Transaction transactionToUpdate);
        public void DeleteTransaction(Transaction transactionToDelete);
    }
}
