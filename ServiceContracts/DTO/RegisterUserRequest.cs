using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class RegisterUserRequest
    {
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Password { get; set; }

        public string? Language { get; set; }
    }
}
