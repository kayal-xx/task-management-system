using TaskManagementApi.DTOs;
using TaskManagementApi.Models;
using TaskManagementApi.Repositories;

namespace TaskManagementApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public ApiResponse<object> GetAllUsers()
        {
            var users = _userRepository.GetAllUsers();

            return new ApiResponse<object>
            {
                Success = true,
                Massage = "Users retrieved successfully",
                Data = users
            };
        }

        public ApiResponse<object> GetUserByID(int id)
        {
            var user = _userRepository.GetUserByID(id);

            if (user == null)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Massage = "User not found"
                };
            }

            return new ApiResponse<object>
            {
                Success = true,
                Massage = "User retrieved successfully",
                Data = user
            };
        }

        public ApiResponse<object> AddUser(CreateUserDto dto)
        {
            User user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email
            };

            bool result = _userRepository.AddUser(user);

            return new ApiResponse<object>
            {
                Success = result,
                Massage = result ? "User added successfully" : "Failed to add user"
            };
        }

        public ApiResponse<object> GetUserWithTasks(int id)
        {
            var user = _userRepository.GetUserWithTasks(id);

            if (user == null)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Massage = "User not found"
                };
            }

            return new ApiResponse<object>
            {
                Success = true,
                Massage = "User retrieved successfully",
                Data = user
            };
        }

    }
}