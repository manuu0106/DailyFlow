using DailyFlow.Application.Interfaces;
using DailyFlow.Domain.Entities;
using DailyFlow.Domain.Enums;
using DailyFlow.Domain.Interfaces;

namespace DailyFlow.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskItem>> GetAllTasksAsync()
        {
            return await _taskRepository.GetAllAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _taskRepository.GetByIdAsync(id);
        }

        public async Task CreateTaskAsync(
            string title,
            string? description,
            DateTime dueDate,
            TaskPriority priority)
        {
            var task = new TaskItem(
                title,
                description,
                dueDate,
                priority);

            await _taskRepository.AddAsync(task);
        }

        public async Task UpdateTaskAsync(TaskItem task)
        {
            await _taskRepository.UpdateAsync(task);
        }

        public async Task DeleteTaskAsync(int id)
        {
            await _taskRepository.DeleteAsync(id);
        }

        public async Task StartTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                throw new Exception("La tarea no existe.");

            task.Start();

            await _taskRepository.UpdateAsync(task);
        }

        public async Task CompleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null)
                throw new Exception("La tarea no existe.");

            task.Complete();

            await _taskRepository.UpdateAsync(task);
        }
    }
}