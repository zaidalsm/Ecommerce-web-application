using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models
{
    public class User
    {
        public String? key { get; set; }

        [Required]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
