using System.ComponentModel.DataAnnotations;

namespace TaskApp.Application.Dtos
{
    public class UpdateTaskItemDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        public bool IsDone { get; set; }
    }
}
