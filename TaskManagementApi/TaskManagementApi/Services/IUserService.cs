using TaskManagementApi.DTOs;

namespace TaskManagementApi.Services
{
    public interface IUserService
    {
        ApiResponse<object> GetAllUsers();
        ApiResponse<object> GetUserByID(int id);
        ApiResponse<object> AddUser(CreateUserDto dto);
        ApiResponse<object> GetUserWithTasks(int id);
    }
}