using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class SignInUserRequest
    {
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Password { get; set; }
    }
}
