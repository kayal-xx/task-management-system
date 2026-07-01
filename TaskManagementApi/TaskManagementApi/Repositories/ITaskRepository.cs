using TaskManagementApi.DTOs;
using TaskManagementApi.Models;

namespace TaskManagementApi.Repositories
{
    public interface ITaskRepository
    {
        List<TaskItemResponseDto> GetAllTasks();

        TaskItemResponseDto GetTaskByID(int id);

        bool AddTask(TaskItem task);

        bool UpdateTask(TaskItem task);

        bool DeleteTask(int id);

        bool ChangeStatus(int id, string status);

        List<TaskItemResponseDto> SearchTasks(string title);

        bool TaskExists(int id);
    }
}