using DailyFlow.Domain.Entities;
using DailyFlow.Domain.Interfaces;

namespace DailyFlow.Infrastructure.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new();

        private int _nextId = 1;

        public Task<IEnumerable<TaskItem>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<TaskItem>>(_tasks);
        }

        public Task<TaskItem?> GetByIdAsync(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            return Task.FromResult(task);
        }

        public Task AddAsync(TaskItem task)
        {
            _tasks.Add(task);

            return Task.CompletedTask;
        }

        public Task UpdateAsync(TaskItem task)
        {
            var existingTask = _tasks.FirstOrDefault(t => t.Id == task.Id);

            if (existingTask == null)
                throw new Exception("La tarea no existe.");

            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);

            if (task != null)
                _tasks.Remove(task);

            return Task.CompletedTask;
        }
    }
}