using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.External.OpenSenseMap.DTO
{
    public class ExternalSignOutUserRequest
    {
        [Required]
        public string? Email { get; set; }
    }
}
