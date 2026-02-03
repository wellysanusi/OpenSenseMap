using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class SignOutUserRequest
    {
        [Required]
        public string? Email { get; set; }
    }
}
