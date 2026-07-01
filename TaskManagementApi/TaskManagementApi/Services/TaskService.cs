using TaskManagementApi.DTOs;
using TaskManagementApi.Models;
using TaskManagementApi.Repositories;

namespace TaskManagementApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public ApiResponse<object> AddTask(CreateTaskItemDto dto)
        {
            TaskItem task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                UserID = dto.UserID,
                CreatedDate = DateTime.Now
            };

            bool result = _taskRepository.AddTask(task);

            return new ApiResponse<object>
            {
                Success = result,
                Massage = result ? "Task Added Successfully" : "Failed to Add Task"
            };
        }

        public ApiResponse<object> GetAllTasks()
        {
            var tasks = _taskRepository.GetAllTasks();

            return new ApiResponse<object>
            {
                Success = true,
                Massage = "Tasks Retrieved Successfully",
                Data = tasks
            };
        }

        public ApiResponse<object> GetTaskByID(int id)
        {
            var task = _taskRepository.GetTaskByID(id);

            return new ApiResponse<object>
            {
                Success = true,
                Massage = "Task Retrieved Successfully",
                Data = task
            };
        }

        public ApiResponse<object> UpdateTask(int id, CreateTaskItemDto dto)
        {
            TaskItem task = new TaskItem
            {
                TaskID = id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                UserID = dto.UserID
            };

            bool result = _taskRepository.UpdateTask(task);

            return new ApiResponse<object>
            {
                Success = result,
                Massage = result ? "Task Updated Successfully" : "Update Failed"
            };
        }

        public ApiResponse<object> DeleteTask(int id)
        {
            bool result = _taskRepository.DeleteTask(id);

            return new ApiResponse<object>
            {
                Success = result,
                Massage = result ? "Task Deleted Successfully" : "Delete Failed"
            };
        }

        public ApiResponse<object> ChangeStatus(int id, ChangeStatusDto dto)
        {
            bool result = _taskRepository.ChangeStatus(id, dto.Status);

            return new ApiResponse<object>
            {
                Success = result,
                Massage = result ? "Status Updated Successfully" : "Update Failed"
            };
        }
    }
}