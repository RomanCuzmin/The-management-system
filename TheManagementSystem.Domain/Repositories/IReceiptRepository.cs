using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IReceiptRepository
    {
        public Task<List<Receipt>> GetAllReceiptsAsync();
        public Task<Receipt?> GetReceiptByIdAsync(int id);
        public Task<List<Receipt>> GetReceiptsByCategoryIdAsync(int categoryId);
        public Task<List<Receipt>> GetReceiptsByDateAsync(DateOnly date);
        public Task<List<Receipt>> GetReceiptsByStoreNameAsync(string storeName);
        public Task<List<Receipt>> GetReceiptsByTotalAmountAsync(decimal  totalAmount);
        public Task<List<Receipt>> GetReceiptsByPaymentMethodAsync(PaymentMethod paymentMenthod);
        public Task<List<Receipt>> GetUserReceiptsAsync(int userId);
        public Task<Receipt?> GetUserReceiptByIdAsync(int id, int userId);
        public Task<List<Receipt>> GetUserReceiptsByCategoryIdAsync(int categoryId, int userId);
        public Task<List<Receipt>> GetUserReceiptsByDateAsync(DateOnly date, int userId);
        public Task<List<Receipt>> GetUserReceiptsByStoreNameAsync(string storeName, int userId);
        public Task<List<Receipt>> GetUsetReceiptsByTotalAmountAsync(decimal totalAmount, int userId);
        public Task<List<Receipt>> GetUserReceiptsByPaymentMethodAsync(PaymentMethod paymentMenthod, int userId);
        public Task<List<Receipt>> GetAllReceiptsWithLoadDataAsync();
        public Task<Receipt?> GetReceiptByIdWithLoadDataAsync(int id);
        public Task<List<Receipt>> GetReceiptsByCategoryIdWithDetailsAsync(int categoryId);
        public Task<List<Receipt>> GetReceiptsByDateWithLoadDataAsync(DateOnly date);
        public Task<List<Receipt>> GetReceiptsByStoreNameWithLoadDataAsync(string storeName);
        public Task<List<Receipt>> GetReceiptsByTotalAmountWithLoadDataAsync(decimal totalAmount);
        public Task<List<Receipt>> GetReceiptsByPaymentMethodWithLoadDataAsync(PaymentMethod paymentMenthod);
        public Task<List<Receipt>> GetReceiptsByUserIdWithLoadDataAsync(int userId);
        public Task<Receipt?> GetUserReceiptByIdWithLoadDataAsync(int id, int userId);
        public Task<List<Receipt>> GetUserReceiptsByCategoryIdWithLoadDataAsync(int categoryId, int userId);
        public Task<List<Receipt>> GetUserReceiptsByDateWithLoadDataAsync(DateOnly date, int userId);
        public Task<List<Receipt>> GetUserReceiptsByStoreNameWithLoadDataAsync(string storeName, int userId);
        public Task<List<Receipt>> GetUserReceiptsByTotalAmountWithDetailsAsync(decimal totalAmount, int userId);
        public Task<List<Receipt>> GetUserReceiptsByPaymentMethodWithLoadDataAsync(PaymentMethod paymentMethod, int userId);
        public void AddReceipt(Receipt receiptToAdd);
        public void UpdateReceipt(Receipt receiptToUpdate);
        public void DeleteReceipt(Receipt receiptToRemove);
    }
}
