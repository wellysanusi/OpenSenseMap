using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.DTO
{
    public class CreateNewSenseBoxRequest
    {
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Grouptag { get; set; }
        [Required]
        public string? Exposure { get; set; }
        [Required]
        public object? Location { get; set; }
        public string? Model { get; set; }
        public object[]? Sensors { get; set; }
        public string? SensorTemplates { get; set; }
        public object? Mqtt { get; set; }
        public object? Ttn { get; set; }
        public bool? UseAuth { get; set; }
        public bool? SharedBox { get; set; }
    }
}
