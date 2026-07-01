using TaskManagementApi.DTOs;

namespace TaskManagementApi.Services
{
    public interface ITaskService
    {
        ApiResponse<object> AddTask(CreateTaskItemDto dto);
        ApiResponse<object> GetAllTasks();
        ApiResponse<object> GetTaskByID(int id);
        ApiResponse<object> UpdateTask(int  id, CreateTaskItemDto dto);
        ApiResponse<object> DeleteTask(int id);
        ApiResponse<object> ChangeStatus(int id, ChangeStatusDto dto);


    }
}
