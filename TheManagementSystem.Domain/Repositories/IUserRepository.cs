using System;
using System.Collections.Generic;
using System.Text;
using TheManagementSystem.Domain.Entities;
using TheManagementSystem.Domain.Enums;

namespace TheManagementSystem.Domain.Repositories
{
    public interface IUserRepository
    {
        public Task<List<User>> GetAllUsersAsync();
        public Task<User?> GetUserByIdAsync(int id);
        public Task<User?> GetUserByEmailAsync(string email);
        public Task<User?> GetUserByEmailAndPasswordAsync(string email, string password);
        public Task<User?> GetUserByPhoneNumberAsync(string phoneNumber);
        public Task<List<User>> GetUsersByNotificationTypeAsync(NotificationType notificationType);
        public Task<List<User>> GetAllUsersWithLoadDataAsync();
        public Task<User?> GetUserByIdWithLoadDataAsync(int id);
        public Task<User?> GetUserByEmailWithLoadDataAsync(string email);
        public Task<User?> GetUserByEmailAndPasswordWithLoadDataAsync(string email, string password);
        public Task<User?> GetUserByPhoneNumberWithLoadDataAsync(string phoneNumber);
        public Task<List<User>> GetUsersByNotificationTypeWithoadDataAsync(NotificationType notificationType);
        public void AddUser(User userToAdd);
        public void UpdateUser(User userToUpdate);
        public void DeleteUser(User userToDelete);
    }
}
