using ShopHub.DTOs;
using ShopHub.Models;
using ShopHub.Repositories.Interfaces;
using ShopHub.Services.Interfaces;
using BCrypt.Net;

namespace ShopHub.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<User> Register(UserDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "User"
            };

            return await _repo.AddUser(user);
        }

        public async Task<string> Login(UserLoginDto dto)
        {
            var users = await _repo.GetAllUsers();
            var user = users.SingleOrDefault(u => u.Username == dto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return "JWT_TOKEN_GENERATED";
        }

        public Task<IEnumerable<User>> GetAllUsers()
            => _repo.GetAllUsers();

        public Task<User?> GetUserById(int id)
            => _repo.GetUserById(id);

        public async Task<User> UpdateUserRole(UpdateUserRoleDto dto)
        {
            var user = await _repo.GetUserById(dto.UserId)
                       ?? throw new Exception("User not found");

            user.Role = dto.Role;
            return await _repo.UpdateUser(user);
        }
    }
}
