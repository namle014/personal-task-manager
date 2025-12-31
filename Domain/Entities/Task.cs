using Domain.Exceptions;
using Domain.ValueObjects;
using TaskStatus = Domain.ValueObjects.TaskStatus;

namespace Domain.Entities
{
    public sealed class Task
    {
        public TaskId Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public TaskStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        private Task(TaskId id, string title, string description, TaskStatus status, DateTime createdAt)
        {
            Id = id;
            Title = title;
            Description = description;
            Status = status;
            CreatedAt = createdAt;
        }

        public static Task Create(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Task title cannot be empty");

            if (title.Length > 200)
                throw new DomainException("Task title cannot exceed 200 characters");

            return new Task(
                id: TaskId.Create(),
                title: title.Trim(),
                description: description?.Trim() ?? string.Empty,
                status: TaskStatus.Todo,
                createdAt: DateTime.UtcNow
            );
        }

        public static Task Reconstitute(
            TaskId id,
            string title,
            string description,
            TaskStatus status,
            DateTime createdAt,
            DateTime? updatedAt = null)
        {
            return new Task(id, title, description, status, createdAt)
            {
                UpdatedAt = updatedAt
            };
        }
        public void UpdateStatus(TaskStatus newStatus)
        {
            if (newStatus is null)
                throw new ArgumentNullException(nameof(newStatus));

            if (!Status.CanTransitionTo(newStatus))
            {
                throw new DomainException(
                    $"Cannot transition from {Status} to {newStatus}. " +
                    "DONE tasks cannot be moved back to TODO.");
            }

            Status = newStatus;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDetails(string title, string description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Task title cannot be empty");

            if (title.Length > 200)
                throw new DomainException("Task title cannot exceed 200 characters");

            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            UpdatedAt = DateTime.UtcNow;
        }

        public bool IsCompleted() => Status.Equals(TaskStatus.Done);

        public bool IsInProgress() => Status.Equals(TaskStatus.Doing);
    }

}
