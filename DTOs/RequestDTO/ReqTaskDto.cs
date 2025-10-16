using System.ComponentModel.DataAnnotations;
using TaskManager.Models.Enums;

namespace TaskManager.DTOs.RequestDTO
{
    public class ReqTaskDto
    {
        [Required]
        public string Title { get; set; }

        public string? Description { get; set; }

        public ICollection<ReqStepDto>? Steps { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public TaskStatusManager Status { get; set; }
        [Required]
        public PriorityLevel Priority { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public List<ReqTagDto> Tags { get; set; }
    }
}
