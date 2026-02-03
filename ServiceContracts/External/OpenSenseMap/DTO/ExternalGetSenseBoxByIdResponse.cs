namespace ServiceContracts.External.OpenSenseMap.DTO
{
    public class ExternalGetSenseBoxByIdResponse
    {
        public string? Code { get; set; }
        public string? Message { get; set; }
        public string? _Id { get; set; }
        public string? Name { get; set; }
        public string? Exposure { get; set; }
        public string? Model { get; set; }
        public string? LastMeasurementAt { get; set; }
        public string? Weblink { get; set; }
        public string? Description { get; set; }
        public string? CreatedAt { get; set; }
        public string? UpdatedAt { get; set; }
        public object? Loc { get; set; }
        public string[]? GroupTag { get; set; }
        public object? CurrentLocation { get; set; }
        public string? Image { get; set; }
        public object[]? Sensors { get; set; }
        public string? Type { get; set; }
        public object? Properties { get; set; }
        public object? Geometries { get; set; }
    }
}
