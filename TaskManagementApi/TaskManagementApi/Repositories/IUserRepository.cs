using TaskManagementApi.Models;
using TaskManagementApi.DTOs;

namespace TaskManagementApi.Repositories
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User GetUserByID (int id);
        bool AddUser(User user);
        bool EmailExists(string email);
        UserWithTasksDto GetUserWithTasks(int UserID);
    }
}
