using System.ComponentModel.DataAnnotations;

namespace TaskManager.DTOs.RequestDTO
{
    public class ReqStepDto
    {
        public string Title { get; set; }
        public bool IsCompleted { get; set; } = false;

        [Required]
        public int TaskItemId { get; set; }
        
    }
}
