using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.External.OpenSenseMap.DTO
{
    public class ExternalSignInUserRequest
    {
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Password { get; set; }
    }
}
