
using TaskState = DailyFlow.Domain.Enums.TaskStatus;
using DailyFlow.Domain.Enums;

namespace DailyFlow.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; private set; }
        public void AssignId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El identificador debe ser mayor que cero.");

            if (Id != 0)
                throw new InvalidOperationException("La tarea ya tiene un identificador.");

            Id = id;
        }
        public string Title { get; private set; }

        public string? Description { get; private set; }

        public DateTime DueDate { get; private set; }

        public TaskPriority Priority { get; private set; }
        public TaskState Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime? CompletedAt { get; private set; }

        public TaskItem(
            string title,
            string? description,
            DateTime dueDate,
            TaskPriority priority)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException(
                    "El título de la tarea es obligatorio.");

            Title = title.Trim();
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            Status = TaskState.Pending;
            CreatedAt = DateTime.Now;
        }
        public void UpdateDetails(
    string title,
    string? description,
    DateTime dueDate,
    TaskPriority priority)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException(
                    "El título de la tarea es obligatorio.");

            Title = title.Trim();
            Description = description;
            DueDate = dueDate;
            Priority = priority;
        }

        public void Start()
        {
            if (Status == TaskState.Completed)
                throw new InvalidOperationException(
                    "No se puede iniciar una tarea completada.");

            Status = TaskState.InProgress;
        }

        public void Complete()
        {
            if (Status == TaskState.Completed)
                throw new InvalidOperationException(
                    "La tarea ya está completada.");

            Status = TaskState.Completed;
            CompletedAt = DateTime.Now;
        }

        }

}