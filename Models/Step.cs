using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManager.Models
{
    public class Step
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }

        [ForeignKey("TaskItem")]
        public int TaskItemId { get; set; }
        public TaskItem TaskItem { get; set; }
    }
}
