using VRLBioVeriSys.Domain.Configurations.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VRLBioVeriSys.Domain.Services.Users
{
    public interface IUserRepository
    {
        Task<Guid> AddAsync(User entity);
        Task<bool> UpdateAsync(User entity, Guid id);
        Task<bool> DeleteAsync(Guid id);
        Task<User?> GetUserAsync(string email);
        Task<User?> GetByIdAsync(Guid id);
        Task<bool> ValidateUserPasswordAsync(string email, string password);
        Task AssignRoleAsync(Guid userId, string role);
        Task<bool> CheckPasswordAsync(string email, string password, bool lockoutOnFailure);
        Task AddUserLoginAsync(UserLogin user);
        Task<List<User>> GetListAsync(
            int skipCount,
            int maxResultCount,
            string? sorting,
            string? filter = null
        );
    }
}