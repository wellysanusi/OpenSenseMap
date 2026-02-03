using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class GetSenseBoxByIdRequest
    {
        [Required]
        public string? SenseBoxId { get; set; }
        public string? Format { get; set; }
    }
}
