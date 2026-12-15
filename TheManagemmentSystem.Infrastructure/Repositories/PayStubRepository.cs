using Microsoft.EntityFrameworkCore;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure.Repositories
{
    public  class PayStubRepository : IPayStubRepository
    {
        private readonly ApplicationDbContext _context;
        public PayStubRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<PayStub>> GetAllPayStubsAsync() => await _context.PayStubs.ToListAsync();
        public async Task<PayStub?> GetPayStubByIdAsync(int id) => await _context.PayStubs.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<PayStub>> GetPayStubsByAccountIdAsync(int accountId) => await _context.PayStubs.Where(x => x.AccountId == accountId).ToListAsync();
        public async Task<List<PayStub>> GetPayStubsByCategoryIdAsync(int categoryId) => await _context.PayStubs.Where(x => x.CategoryId == categoryId).ToListAsync();
        public async  Task<List<PayStub>> GetPayStubsByTransactionIdAsync(int transactionId) => await _context.PayStubs.Where(x => x.TransactionId == transactionId).ToListAsync();
        public async Task<List<PayStub>> GetPayStubsByPlaceOfWorkIdAsync(int placeOfWorkId) => await _context.PayStubs.Where(x => x.PlaseOfWorkId == placeOfWorkId).ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubsAsync(int userId) => await _context.PayStubs.Where(x => x.UserId == userId).ToListAsync();
        public async Task<PayStub?> GetUserPayStubByIdAsync(int id, int userId) => await _context.PayStubs.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<List<PayStub>> GetUserPayStubsByAccountIdAsync(int accountId, int userId) => await _context.PayStubs.Where(x => x.AccountId == accountId && x.UserId == userId).ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubsByCategoryIdAsync(int categoryId, int userId) => await _context.PayStubs.Where(x => x.CategoryId == categoryId && x.UserId == userId).ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubsByTransactionIdAsync(int transactionId, int userId) => await _context.PayStubs.Where(x => x.TransactionId == transactionId && x.UserId == userId).ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubsByPlaceOfWorkIdAsync(int plaseOfWorkId, int userId) => await _context.PayStubs.Where(x => x.PlaseOfWorkId == plaseOfWorkId && x.UserId == userId).ToListAsync();
        public async Task<List<PayStub>> GetAllPayStubsWithLoadDataAsync() => await _context.PayStubs
                                                                                            .Include(x => x.User)
                                                                                            .Include(x => x.PlaseOfWork)
                                                                                            .Include(x => x.Account)
                                                                                            .Include(x => x.Category)
                                                                                            .Include(x => x.Transaction)
                                                                                            .ToListAsync();
        public async Task<PayStub?> GetPayStubByIdWithLoadDataAsync(int id) => await _context.PayStubs
                                                                                             .Include(x => x.User)
                                                                                             .Include(x => x.PlaseOfWork)
                                                                                             .Include(x => x.Account)
                                                                                             .Include(x => x.Category)
                                                                                             .Include (x => x.Transaction)
                                                                                             .SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<PayStub>> GetPayStubsByAccountIdWithLoadDataAsync(int accountId) => await _context.PayStubs
                                                                                                                 .Include(x => x.User)
                                                                                                                 .Include(x => x.PlaseOfWork)
                                                                                                                 .Include(x => x.Account)
                                                                                                                 .Include(x => x.Category)
                                                                                                                 .Include(x => x.Transaction)
                                                                                                                 .Where(x => x.AccountId == accountId)
                                                                                                                 .ToListAsync();
        public async Task<List<PayStub>> GetPayStubsByCategoryIdWithLoadDataAsync(int categoryId) => await _context.PayStubs
                                                                                                                   .Include(x => x.User)
                                                                                                                   .Include(x => x.PlaseOfWork)
                                                                                                                   .Include(x => x.Account)
                                                                                                                   .Include(x => x.Category)
                                                                                                                   .Include(x => x.Transaction)
                                                                                                                   .Where(x => x.CategoryId == categoryId)
                                                                                                                   .ToListAsync();
        public async Task<List<PayStub>> GetPayStubByTransactionIdWithLoadDataAsync(int transactionId) => await _context.PayStubs
                                                                                                                        .Include(x => x.User)
                                                                                                                        .Include(x => x.PlaseOfWork)
                                                                                                                        .Include(x => x.Account)
                                                                                                                        .Include(x => x.Category)
                                                                                                                        .Include(x => x.Transaction)
                                                                                                                        .Where(x => x.TransactionId == transactionId)
                                                                                                                        .ToListAsync();
        public async Task<List<PayStub>> GetPayStubsByPlaceOfWorkIdWithLoadDataAsync(int plaseOfWorkId) => await _context.PayStubs
                                                                                                                         .Include(x => x.User)
                                                                                                                         .Include(x => x.PlaseOfWork)
                                                                                                                         .Include(x => x.Account)
                                                                                                                         .Include(x => x.Category)
                                                                                                                         .Include(x => x.Transaction)
                                                                                                                         .Where(x => x.PlaseOfWorkId == plaseOfWorkId)
                                                                                                                         .ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubsWithLoadDataAsync(int userId) => await _context.PayStubs
                                                                                                           .Include(x => x.User)
                                                                                                           .Include(x => x.PlaseOfWork)
                                                                                                           .Include(x => x.Account)
                                                                                                           .Include(x => x.Category)
                                                                                                           .Include(x => x.Transaction)
                                                                                                           .Where(x => x.UserId == userId)
                                                                                                           .ToListAsync();
        public async Task<PayStub?> GetUserPayStubByIdWithLoadDataAsync(int userId, int id) => await _context.PayStubs
                                                                                                             .Include(x => x.User)
                                                                                                             .Include(x => x.PlaseOfWork)
                                                                                                             .Include(x => x.Account)
                                                                                                             .Include(x => x.Category)
                                                                                                             .Include(x => x.Transaction)
                                                                                                             .SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id);
        public async Task<List<PayStub>> GetUserPayStubsByAccountIdWithLoadDataAsync(int userId, int accountId) => await _context.PayStubs
                                                                                                                                 .Include(x => x.User)
                                                                                                                                 .Include(x => x.PlaseOfWork)
                                                                                                                                 .Include(x => x.Account)
                                                                                                                                 .Include(x => x.Category)
                                                                                                                                 .Include(x => x.Transaction)
                                                                                                                                 .Where(x => x.UserId == userId && x.AccountId == accountId)
                                                                                                                                 .ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubsByCategoryIdWithLoadDayaAsync(int userId, int categoryId) => await _context.PayStubs
                                                                                                                                   .Include(x => x.User)
                                                                                                                                   .Include(x => x.PlaseOfWork)
                                                                                                                                   .Include(x => x.Account)
                                                                                                                                   .Include(x => x.Category)
                                                                                                                                   .Include(x => x.Transaction)
                                                                                                                                   .Where(x => x.UserId == userId && x.CategoryId == categoryId)
                                                                                                                                   .ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubsByPlaceOfWorkIdWithLoadDataAsync(int userId, int plaseOfWorkId) => await _context.PayStubs
                                                                                                                                         .Include(x => x.User)
                                                                                                                                         .Include(x => x.PlaseOfWork)
                                                                                                                                         .Include(x => x.Account)
                                                                                                                                         .Include(x => x.Category)
                                                                                                                                         .Include(x => x.Transaction)
                                                                                                                                         .Where(x => x.UserId == userId && x.PlaseOfWorkId == plaseOfWorkId)
                                                                                                                                         .ToListAsync();
        public async Task<List<PayStub>> GetUserPayStubByTransactionIdWithLoadDataAsync(int userId, int transactionId) => await _context.PayStubs
                                                                                                                                        .Include(x => x.User)
                                                                                                                                        .Include(x => x.PlaseOfWork)
                                                                                                                                        .Include(x => x.Account)
                                                                                                                                        .Include(x => x.Category)
                                                                                                                                        .Include(x => x.Transaction)
                                                                                                                                        .Where(x => x.UserId == userId  && x.TransactionId == transactionId)
                                                                                                                                        .ToListAsync();
        public async void AddPayStub(PayStub billingStatementToAdd) => _context.PayStubs.Add(billingStatementToAdd);
        public  void UpdatePayStub(PayStub billingStatementToUpdate) => _context.PayStubs.Update(billingStatementToUpdate);
        public void DeletePayStub(PayStub billingStatementToDelete) => _context.PayStubs.Remove(billingStatementToDelete);
    }
}
