using Task = Domain.Entities.Task;

namespace Application.DTOs
{
    public sealed class TaskResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public static TaskResponse FromEntity(Task task)
        {
            return new TaskResponse
            {
                Id = task.Id.Value,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status.Value,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt
            };
        }
    }
}
