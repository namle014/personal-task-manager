namespace Application.DTOs
{
    public sealed class GetTasksByStatusRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}
