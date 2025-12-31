namespace Application.DTOs
{
    public sealed class UpdateTaskStatusRequest
    {
        public Guid TaskId { get; set; }
        public string NewStatus { get; set; } = string.Empty;
    }
}
