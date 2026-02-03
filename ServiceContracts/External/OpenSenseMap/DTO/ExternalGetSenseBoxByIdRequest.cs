using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.External.OpenSenseMap.DTO
{
    public class ExternalGetSenseBoxByIdRequest
    {
        [Required]
        public string? SenseBoxId { get; set; }
        public string? Format { get; set; }
    }
}
