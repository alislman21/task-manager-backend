using TaskManager.DTOs.RequestDTO;

namespace TaskManager.DTOs.ResponseDTO
{
    public class ResTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Priority { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<ResStepDto> Steps { get; set; }
        public List<ReqTagDto> Tags { get; set; }
        public int UserId { get; set; }
    }
}
