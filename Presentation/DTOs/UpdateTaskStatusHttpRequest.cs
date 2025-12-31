using System.ComponentModel.DataAnnotations;

namespace Presentation.DTOs
{
    public sealed class UpdateTaskStatusHttpRequest
    {
        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(TODO|DOING|DONE)$",
            ErrorMessage = "Status must be TODO, DOING, or DONE")]
        public string Status { get; set; } = string.Empty;
    }
}
