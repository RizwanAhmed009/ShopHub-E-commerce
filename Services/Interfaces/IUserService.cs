using ShopHub.DTOs;
using ShopHub.Models;

namespace ShopHub.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> Register(UserDto dto);
        Task<string> Login(UserLoginDto dto);
        Task<IEnumerable<User>> GetAllUsers();
        Task<User?> GetUserById(int id);
        Task<User> UpdateUserRole(UpdateUserRoleDto dto);
    }
}
