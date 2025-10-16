using System.ComponentModel.DataAnnotations;

namespace TaskManager.DTOs.RequestDTO
{
    public class ReqLoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(8, ErrorMessage ="Please Enter at least 8 characters")]
        public string Password { get; set; }

    }
}
