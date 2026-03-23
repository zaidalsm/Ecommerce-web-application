using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class Log_in
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
