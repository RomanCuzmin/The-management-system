using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IWorkDayRepository
    {
        public Task<List<WorkDay>> GetAllWorkDaysAsync();
        public Task<WorkDay?> GetWorkDayByIdAsync(int id);
        public Task<List<WorkDay>> GetWorkDaysByPlaceOfWorkIdAsync(int plaseOfWorkId);
        public Task<List<WorkDay>> GetWorkDaysByPayStubIdAsync(int billingStatementId);
        public Task<List<WorkDay>> GetWorkDaysByDateAsync(DateOnly date);
        public Task<List<WorkDay>> GetUserWorkDaysByDateAsync(DateOnly date, int userId);
        public Task<List<WorkDay>> GetWorkDaysByTotalWorkHoursAsync(int totalWorkHours);
        public Task<List<WorkDay>> GetUserWorkDaysAsync(int userId);
        public Task<WorkDay?> GetUserWorkDayByIdAndUserId(int id, int userId);
        public Task<List<WorkDay>> GetUserWorkDaysByPlaceOfWorkIdAsync(int plaseOfWorkId, int userId);
        public Task<List<WorkDay>> GetUserWorkDaysByPayStubIdAsync(int billingStatementId, int userId);
        public Task<List<WorkDay>> GetUserIdWorkDaysByTotalWorkHoursAsync(int totalWorkHours, int userId);
        public Task<List<WorkDay>> GetAllWorkDaysWithLoadDataAsync();
        public Task<WorkDay?> GetWorkDayByIdWithLoadDataAsync(int id);
        public Task<List<WorkDay>> GetWorkDaysByPlaceOfWorkIdWithLoadDataAsync(int plaseOfWorkId);
        public Task<List<WorkDay>> GetWorkDaysByPayStubIdWithLoadDataAsync(int billingStatementId);
        public Task<List<WorkDay>> GetWorkDaysByDateWithLoadDataAsync(DateOnly date);
        public Task<List<WorkDay>> GetUserWorkDaysByDateWithLoadDataAsync(DateOnly date, int userId);
        public Task<List<WorkDay>> GetWorkDaysByTotalWorkHoursWithLoadDataAsync(int totalWorkHours);
        public Task<List<WorkDay>> GetUserWorkDaysWithLoadDataAsync(int userId);
        public Task<WorkDay?> GetUserWorkDayByIdWithLoadDataAsync(int id, int userId);
        public Task<List<WorkDay>> GetUserWorkDaysByPlaceOfWorkIdWithLoadDataAsync(int plaseOfWorkId, int userId);
        public Task<List<WorkDay>> GetUserWorkDaysByBillingStatementIdWithLoadDataAsync(int billingStatementId, int userId);
        public Task<List<WorkDay>> GetUserWorkDaysByTotalWorkHoursWithLoadDataAsync(int totalWorkHours, int userId);
        public void AddWorkDay(WorkDay workDayToAdd);
        public void UpdateWorkDay(WorkDay workDayToUpdate);
        public void DeleteWorkDay(WorkDay workDayToRemove);
    }
}
