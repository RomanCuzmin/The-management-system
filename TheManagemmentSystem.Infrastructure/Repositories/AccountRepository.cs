using Microsoft.EntityFrameworkCore;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;
        public AccountRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
        public async Task<List<Account>> GetAllAccountsAsync() => await _context.Accounts.ToListAsync();
        public async Task<Account?> GetAccountByIdAsync(int id) => await _context.Accounts.SingleOrDefaultAsync(x => x.Id == id);
        public async Task<List<Account>> GetAccountsByNameAsync(string name) => await _context.Accounts.Where(x => x.Name == name).ToListAsync();
        public async Task<List<Account>> GetAccountsByTypeAsync(AccountType type) => await _context.Accounts.Where(x =>x.Type == type).ToListAsync();
        public async Task<List<Account>> GetAccountsByCurrencyAsync(Currency currency) => await _context.Accounts.Where(x => x.Currency == currency).ToListAsync();
        public async Task<List<Account>> GetUserAccountsAsync(int userId) => await _context.Accounts.Where(x => x.UserId == userId).ToListAsync();                                                         
        public async Task<Account?> GetUserAccountByIdAsync(int id, int userId) => await _context.Accounts.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        public async Task<Account?> GetUserAccountByNameAsync(string name, int userId) => await _context.Accounts.SingleOrDefaultAsync(x => x.Name == name && x.UserId == userId);
        public async Task<List<Account>> GetUserAccountsByTypeAsync(AccountType type, int userId) => await _context.Accounts.Where(x => x.Type == type && x.UserId == userId).ToListAsync();
        public async Task<List<Account>> GetUserAccountsByCurrencyAsync(Currency currency, int userId) => await _context.Accounts.Where(x => x.Currency == currency && x.UserId == userId).ToListAsync();
        public async Task<List<Account>> GetAllAccountsWithTransactionsAsync() => await _context.Accounts.Include(x => x.Transactions).ToListAsync();
        public async Task<Account?> GetAccountByIdWithTransactionsAsync(int id) => await _context.Accounts.Include(x => x.Transactions).SingleOrDefaultAsync(x =>  x.Id == id);
        public async Task<List<Account>> GetAccountsByNameWithTransactionsAsync(string name) => await _context.Accounts.Include(x => x.Transactions).Where(x => x.Name == name).ToListAsync();
        public Task<List<Account>> GetAccountsByTypeWithTransactionsAsync(AccountType type) => _context.Accounts.Include(x => x.Transactions).Where(x => x.Type == type).ToListAsync();
        public async Task<List<Account>> GetAccountsByCurrencyWithTransactionsAsync(Currency currency) => await _context.Accounts.Include(x => x.Transactions).Where(x => x.Currency == currency).ToListAsync();
        public async Task<List<Account>> GetUserAccountsWithTransactionsAsync(int userId) => await _context.Accounts.Include(x => x.Transactions).Where(x => x.UserId == userId).ToListAsync();
        public async Task<Account?> GetUserAccountByIdWithTransactionsAsync(int userId, int id) => await _context.Accounts.Include(x => x.Transactions).SingleOrDefaultAsync(x => x.UserId == userId && x.Id == id);
        public async Task<Account?> GetUserAccountByNameWithTransactionsAsync(int userId, string name) => await _context.Accounts.Include(x => x.Transactions).SingleOrDefaultAsync(x => x.UserId == userId && x.Name == name);
        public async Task<List<Account>> GetUserAccountsByTypeWithTransactionsAsync(int userId, AccountType type) => await _context.Accounts.Include(x => x.Transactions).Where(x => x.UserId == userId && x.Type == type).ToListAsync();
        public async Task<List<Account>> GetUserAccountsByCurrencyWithTransactionsAsync(int userId, Currency currency) => await _context.Accounts.Include(x => x.Transactions).Where(x => x.UserId == userId && x.Currency == currency).ToListAsync();
        public void AddAccount(Account accountToAdd) =>  _context.Accounts.Add(accountToAdd);
        public void UpdateAccount(Account accountToUpdate) => _context.Accounts.Update(accountToUpdate);
        public void DeleteAccount(Account accountToDelete) => _context.Accounts.Remove(accountToDelete);
    }
}
