using ShopHub.Models;

namespace ShopHub.Repositories.Interfaces
{
    public interface IUserRepository
    {

        Task<IEnumerable<User>> GetAllUsers();
        Task<User?> GetUserById(int id);
        Task<User> AddUser(User user);
        Task<User> UpdateUser(User user);
        Task<bool> DeleteUser(int id);
    }
}
