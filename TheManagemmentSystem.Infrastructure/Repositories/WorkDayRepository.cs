using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Repositories;

namespace TheManagemmentSystem.Infrastructure.Repositories;

public class WorkDayRepository : IWorkDayRepository
{
    private readonly ApplicationDbContext _context;
    public WorkDayRepository(ApplicationDbContext context) => _context = context ?? throw new ArgumentNullException(nameof(context));
    public async Task<List<WorkDay>> GetAllWorkDaysAsync() => await _context.WorkDays.ToListAsync();
    public async Task<WorkDay?> GetWorkDayByIdAsync(int id) => await _context.WorkDays.SingleOrDefaultAsync(x => x.Id == id);
    public async Task<List<WorkDay>> GetWorkDaysByPlaceOfWorkIdAsync(int plaseOfWorkId) => await _context.WorkDays.Where(x => x.PlaseOfWorkId == plaseOfWorkId).ToListAsync();
    public Task<List<WorkDay>> GetWorkDaysByPayStubIdAsync(int billingStatementId) => _context.WorkDays.Where(x => x.BillingStatementId == billingStatementId).ToListAsync();
    public async Task<List<WorkDay>> GetWorkDaysByDateAsync(DateOnly date) => await _context.WorkDays.Where(x => x.Date == date).ToListAsync();
    public async Task<List<WorkDay>> GetWorkDaysByTotalWorkHoursAsync(int totalWorkHours) => await _context.WorkDays.Where(x => x.TotalWorkHours == totalWorkHours).ToListAsync();
    public async Task<List<WorkDay>> GetUserWorkDaysAsync(int userId) => await _context.WorkDays.Where(x =>x.UserId == userId).ToListAsync();
    public async Task<WorkDay?> GetUserWorkDayByIdAndUserId(int id, int userId) => await _context.WorkDays.SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);
    public async Task<List<WorkDay>> GetUserWorkDaysByPlaceOfWorkIdAsync(int plaseOfWorkId, int userId) => await _context.WorkDays.Where(x => x.PlaseOfWorkId == plaseOfWorkId && x.UserId == userId).ToListAsync(); 
    public async Task<List<WorkDay>> GetUserWorkDaysByPayStubIdAsync(int billingStatementId, int userId) => await _context.WorkDays.Where(x => x.BillingStatementId == billingStatementId && x.UserId == userId).ToListAsync();
    public async Task<List<WorkDay>> GetUserWorkDaysByDateAsync(DateOnly date, int userId) => await _context.WorkDays.Where(x => x.Date == date && x.UserId == userId).ToListAsync();
    public async Task<List<WorkDay>> GetUserIdWorkDaysByTotalWorkHoursAsync(int totalWorkHours, int userId) => await _context.WorkDays.Where(x => x.TotalWorkHours == totalWorkHours && x.UserId == userId).ToListAsync();
    public async Task<List<WorkDay>> GetAllWorkDaysWithLoadDataAsync() => await _context.WorkDays
                                                                                        .Include(x => x.PlaseOfWork)
                                                                                        .Include(x => x.PayStubs)
                                                                                        .ToListAsync();
    public async Task<WorkDay?> GetWorkDayByIdWithLoadDataAsync(int id) => await _context.WorkDays
                                                                                         .Include(x => x.PlaseOfWork)
                                                                                         .Include(x => x.PayStubs)
                                                                                         .SingleOrDefaultAsync(x => x.Id == id);
    public async Task<List<WorkDay>> GetWorkDaysByPlaceOfWorkIdWithLoadDataAsync(int plaseOfWorkId) => await _context.WorkDays
                                                                                                                     .Include(x => x.PlaseOfWork)
                                                                                                                     .Include(x => x.PayStubs)
                                                                                                                     .Where(x => x.PlaseOfWorkId  == plaseOfWorkId)
                                                                                                                     .ToListAsync();
    public async Task<List<WorkDay>> GetWorkDaysByPayStubIdWithLoadDataAsync(int billingStatementId) => await _context.WorkDays
                                                                                                                 .Include(x => x.PlaseOfWork)
                                                                                                                 .Include(x => x.PayStubs)
                                                                                                                 .Where(x => x.BillingStatementId == billingStatementId)
                                                                                                                 .ToListAsync();
    public async Task<List<WorkDay>> GetWorkDaysByDateWithLoadDataAsync(DateOnly date) => await _context.WorkDays
                                                                                                        .Include(x => x.PlaseOfWork)
                                                                                                        .Include(x => x.PayStubs)
                                                                                                        .Where(x => x.Date == date)
                                                                                                        .ToListAsync();
    public async Task<List<WorkDay>> GetWorkDaysByTotalWorkHoursWithLoadDataAsync(int totalWorkHours) => await _context.WorkDays
                                                                                                                       .Include(x => x.PlaseOfWork)
                                                                                                                       .Include(x => x.PayStubs)
                                                                                                                       .Where(x => x.TotalWorkHours == totalWorkHours)
                                                                                                                       .ToListAsync();
    public async Task<List<WorkDay>> GetUserWorkDaysWithLoadDataAsync(int userId) => await _context.WorkDays
                                                                                                   .Include(x => x.PlaseOfWork)
                                                                                                   .Include(x => x.PayStubs)
                                                                                                   .Where(x => x.UserId == userId)
                                                                                                   .ToListAsync();
    public async Task<WorkDay?> GetUserWorkDayByIdWithLoadDataAsync(int id, int userId) => await _context.WorkDays
                                                                                                         .Include(x => x.PlaseOfWork)
                                                                                                         .Include(x => x.PayStubs)
                                                                                                         .SingleOrDefaultAsync(x => x.Id == id && x.UserId == userId);                                                                                          
    public async Task<List<WorkDay>> GetUserWorkDaysByPlaceOfWorkIdWithLoadDataAsync(int plaseOfWorkId, int userId) => await _context.WorkDays
                                                                                                                                     .Include(x => x.PlaseOfWork)
                                                                                                                                     .Include (x => x.PayStubs)
                                                                                                                                     .Where(x => x.PlaseOfWorkId == plaseOfWorkId && x.UserId == userId)
                                                                                                                                     .ToListAsync();
    public async Task<List<WorkDay>> GetUserWorkDaysByBillingStatementIdWithLoadDataAsync(int billingStatementId, int userId) => await _context.WorkDays
                                                                                                                                               .Include(x => x.PlaseOfWork)
                                                                                                                                               .Include(x => x.PayStubs)
                                                                                                                                               .Where(x => x.BillingStatementId == billingStatementId && x.UserId == userId)
                                                                                                                                               .ToListAsync();
    public async Task<List<WorkDay>> GetUserWorkDaysByTotalWorkHoursWithLoadDataAsync(int totalWorkHours, int userId) => await _context.WorkDays
                                                                                                                                       .Include(x => x.PlaseOfWork)
                                                                                                                                       .Include(x => x.PayStubs)
                                                                                                                                       .Where(x => x.TotalWorkHours == totalWorkHours && x.UserId == userId)
                                                                                                                                       .ToListAsync();
    public async Task<List<WorkDay>> GetUserWorkDaysByDateWithLoadDataAsync(DateOnly date, int userId) => await _context.WorkDays
                                                                                                                        .Include(x => x.PlaseOfWork)
                                                                                                                        .Include(x => x.PayStubs)
                                                                                                                        .Where(x => x.Date == date && x.UserId == userId)
                                                                                                                        .ToListAsync();
    public void AddWorkDay(WorkDay workDayToAdd) => _context.WorkDays.Add(workDayToAdd);
    public void UpdateWorkDay(WorkDay workDayToUpdate) => _context.WorkDays.Update(workDayToUpdate);
    public void DeleteWorkDay(WorkDay workDayToRemove) => _context.WorkDays.Remove(workDayToRemove);
}
