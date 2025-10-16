using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using TaskManager.Models.Enums;

namespace TaskManager.Models
{

  

    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatusManager Status { get; set; }
        public  PriorityLevel Priority { get; set; }

        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;


        public ICollection<Step> Steps { get; set; }
        public ICollection<Tag> Tags { get; set; }
       
        // Foreign Key
        [ForeignKey("User")]
        public int UserId { get; set; }

        [JsonIgnore]
        public User User { get; set; }


    }
}
