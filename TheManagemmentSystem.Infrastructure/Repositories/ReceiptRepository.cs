using Microsoft.EntityFrameworkCore;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure.Repositories
{
    public class ReceiptRepository : IReceiptRepository
    {
        private readonly ApplicationDbContext _context;
        public ReceiptRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<Receipt>> GetAllReceiptsAsync() => await _context.Receipts.ToListAsync();
        public async Task<Receipt?> GetReceiptByIdAsync(int id) => await _context.Receipts.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Receipt>> GetReceiptsByCategoryIdAsync(int categoryId) => await _context.Receipts.Where(x => x.CategoryId == categoryId).ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByDateAsync(DateOnly date) => await _context.Receipts.Where(x=> x.Date == date).ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByPaymentMethodAsync(PaymentMethod paymentMenthod) => await _context.Receipts.Where(x => x.PaymentMethod == paymentMenthod).ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByStoreNameAsync(string storeName) => await _context.Receipts.Where(x => x.StoreName == storeName).ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByTotalAmountAsync(decimal totalAmount) => await _context.Receipts.Where(x => x.TotalAmount == totalAmount).ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsAsync(int userId) => await _context.Receipts.Where(x => x.UserId == userId).ToListAsync();
        public async Task<Receipt?> GetUserReceiptByIdAsync(int id, int userId) => await _context.Receipts.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Receipt>> GetUserReceiptsByCategoryIdAsync(int categoryId, int userId) => await _context.Receipts.Where(x => x.CategoryId == categoryId && x.UserId == userId).ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsByDateAsync(DateOnly date, int userId) => await _context.Receipts.Where(x => x.Date == date && x.UserId == userId).ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsByPaymentMethodAsync(PaymentMethod paymentMenthod, int userId) => await _context.Receipts.Where(x => x.PaymentMethod == paymentMenthod && x.UserId == userId).ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsByStoreNameAsync(string storeName, int userId) => await _context.Receipts.Where(x => x.StoreName == storeName && x.UserId == userId).ToListAsync();
        public async Task<List<Receipt>> GetUsetReceiptsByTotalAmountAsync(decimal totalAmount, int userId) => await _context.Receipts.Where(x => x.TotalAmount == totalAmount && x.UserId == userId).ToListAsync();
        public async Task<List<Receipt>> GetAllReceiptsWithLoadDataAsync() => await _context.Receipts
                                                                                            .Include(x => x.Category)
                                                                                            .Include(x => x.Items)
                                                                                            .Include(x => x.User)
                                                                                            .ToListAsync();
        public async Task<Receipt?> GetReceiptByIdWithLoadDataAsync(int id) => await _context.Receipts
                                                                                             .Include(x => x.Category)
                                                                                             .Include(x => x.Items)
                                                                                             .Include(x => x.User)
                                                                                             .SingleOrDefaultAsync(x => x.Id == id);                                        
        public async Task<List<Receipt>> GetReceiptsByCategoryIdWithDetailsAsync(int categoryId) => await _context.Receipts
                                                                                                                  .Include(x => x.Category)
                                                                                                                  .Include(x => x.Items)
                                                                                                                  .Include(x => x.User)
                                                                                                                  .Where(x => x.CategoryId == categoryId)
                                                                                                                  .ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByDateWithLoadDataAsync(DateOnly date) => await _context.Receipts
                                                                                                           .Include(x => x.Category)
                                                                                                           .Include(x => x.Items)
                                                                                                           .Include(x => x.User)
                                                                                                           .Where(x => x.Date == date)
                                                                                                           .ToListAsync(); 
        public async Task<List<Receipt>> GetReceiptsByPaymentMethodWithLoadDataAsync(PaymentMethod paymentMenthod) => await _context.Receipts
                                                                                                                                    .Include(x => x.Category)
                                                                                                                                    .Include(x => x.Items)
                                                                                                                                    .Include(x => x.User)
                                                                                                                                    .Where(x => x.PaymentMethod == paymentMenthod)
                                                                                                                                    .ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByStoreNameWithLoadDataAsync(string storeName) => await _context.Receipts
                                                                                                                    .Include(x => x.Category)
                                                                                                                    .Include(x => x.Items)
                                                                                                                    .Include(x => x.User)
                                                                                                                    .Where(x => x.StoreName == storeName)
                                                                                                                    .ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByTotalAmountWithLoadDataAsync(decimal totalAmount) => await _context.Receipts
                                                                                                                         .Include(x => x.Category)
                                                                                                                         .Include(x => x.Items)
                                                                                                                         .Where(x => x.TotalAmount == totalAmount)
                                                                                                                         .ToListAsync();
        public async Task<List<Receipt>> GetReceiptsByUserIdWithLoadDataAsync(int userId) => await _context.Receipts
                                                                                                           .Include(x => x.Category)
                                                                                                           .Include (x => x.Items)
                                                                                                           .Where(x => x.UserId == userId)
                                                                                                           .ToListAsync();
        public async Task<Receipt?> GetUserReceiptByIdWithLoadDataAsync(int id, int userId) => await _context.Receipts
                                                                                                             .Include(x => x.Category)
                                                                                                             .Include(x => x.Items)
                                                                                                             .SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<Receipt>> GetUserReceiptsByCategoryIdWithLoadDataAsync(int categoryId, int userId) => await _context.Receipts
                                                                                                                                   .Include(x => x.Category)
                                                                                                                                   .Include(x => x.Items)
                                                                                                                                   .Where(x => x.CategoryId == categoryId && x.UserId == userId)
                                                                                                                                   .ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsByDateWithLoadDataAsync(DateOnly date, int userId) => await _context.Receipts
                                                                                                                            .Include(x => x.Category)
                                                                                                                            .Include(x => x.Items)
                                                                                                                            .Where(x => x.Date == date && x.UserId == userId)
                                                                                                                            .ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsByPaymentMethodWithLoadDataAsync(PaymentMethod paymentMenthod, int userId) => await _context.Receipts
                                                                                                                                                    .Include(x => x.Category)
                                                                                                                                                    .Include(x => x.Items)
                                                                                                                                                    .Where(x => x.PaymentMethod == paymentMenthod && x.UserId == userId)
                                                                                                                                                    .ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsByStoreNameWithLoadDataAsync(string storeName, int userId) => await _context.Receipts
                                                                                                                                    .Include(x => x.Category)
                                                                                                                                    .Include(x => x.Items)
                                                                                                                                    .Where(x => x.StoreName == storeName && x.UserId == userId)
                                                                                                                                    .ToListAsync();
        public async Task<List<Receipt>> GetUserReceiptsByTotalAmountWithDetailsAsync(decimal totalAmount, int userId) => await _context.Receipts
                                                                                                                                        .Include(x => x.Category)
                                                                                                                                        .Include(x => x.Items)
                                                                                                                                        .Where(x => x.TotalAmount == totalAmount && x.UserId == userId)
                                                                                                                                        .ToListAsync();
        public void AddReceipt(Receipt receiptToAdd) => _context.Receipts.Add(receiptToAdd);
        public void UpdateReceipt(Receipt receiptToUpdate) => _context.Receipts.Update(receiptToUpdate);
        public void DeleteReceipt(Receipt receiptToRemove) => _context.Receipts.Remove(receiptToRemove);
    }
}
