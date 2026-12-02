using DailyFlow.Domain.Entities;
using DailyFlow.Domain.Enums;

namespace DailyFlow.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetAllTasksAsync();

        Task<TaskItem?> GetTaskByIdAsync(int id);

        Task CreateTaskAsync(
            string title,
            string? description,
            DateTime dueDate,
            TaskPriority priority);

        Task UpdateTaskAsync(TaskItem task);

        Task DeleteTaskAsync(int id);

        Task StartTaskAsync(int id);

        Task CompleteTaskAsync(int id);
    }
}