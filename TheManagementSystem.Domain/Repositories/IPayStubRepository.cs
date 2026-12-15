using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TheManagementSystem.Domain.Entities;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IPayStubRepository
    {
        public Task<List<PayStub>> GetAllPayStubsAsync();
        public Task<PayStub?> GetPayStubByIdAsync(int id);
        public Task<List<PayStub>> GetPayStubsByAccountIdAsync(int accountId);
        public Task<List<PayStub>> GetPayStubsByTransactionIdAsync(int transactionId);
        public Task<List<PayStub>> GetPayStubsByCategoryIdAsync(int categoryId);
        public Task<List<PayStub>> GetPayStubsByPlaceOfWorkIdAsync(int plaseOfWorkId);
        public Task<List<PayStub>> GetUserPayStubsAsync(int userId);
        public Task<PayStub?> GetUserPayStubByIdAsync(int id, int userId);
        public Task<List<PayStub>> GetUserPayStubsByAccountIdAsync(int accountId, int userId);
        public Task<List<PayStub>> GetUserPayStubsByTransactionIdAsync(int transactionId, int userId);
        public Task<List<PayStub>> GetUserPayStubsByCategoryIdAsync(int categoryId, int userId);
        public Task<List<PayStub>> GetUserPayStubsByPlaceOfWorkIdAsync(int plaseOfWorkId, int userId);
        public Task<List<PayStub>> GetAllPayStubsWithLoadDataAsync();
        public Task<PayStub?> GetPayStubByIdWithLoadDataAsync(int id);
        public Task<List<PayStub>> GetPayStubsByAccountIdWithLoadDataAsync(int accountId);
        public Task<List<PayStub>> GetPayStubByTransactionIdWithLoadDataAsync(int transactionId);
        public Task<List<PayStub>> GetPayStubsByCategoryIdWithLoadDataAsync(int categoryId);
        public Task<List<PayStub>> GetPayStubsByPlaceOfWorkIdWithLoadDataAsync(int plaseOfWorkId);
        public Task<List<PayStub>> GetUserPayStubsWithLoadDataAsync(int userId);
        public Task<PayStub?> GetUserPayStubByIdWithLoadDataAsync(int userId ,int id);
        public Task<List<PayStub>> GetUserPayStubsByAccountIdWithLoadDataAsync(int userId, int accountId);
        public Task<List<PayStub>> GetUserPayStubByTransactionIdWithLoadDataAsync(int userId, int transactionId);
        public Task<List<PayStub>> GetUserPayStubsByCategoryIdWithLoadDayaAsync(int userId, int categoryId);
        public Task<List<PayStub>> GetUserPayStubsByPlaceOfWorkIdWithLoadDataAsync(int userId, int plaseOfWorkId);
        public void AddPayStub(PayStub payStubToAdd);
        public void UpdatePayStub(PayStub payStubToUpdate);
        public void DeletePayStub(PayStub payStubToDelete);
    }
}
