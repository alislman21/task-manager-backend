using System.ComponentModel.DataAnnotations;

namespace TaskManager.DTOs.RequestDTO
{
    public class ReqTagDto
    {

        public int? Id { get; set; }

        [MaxLength(50)]
        public string? Name { get; set; }
    }
}
