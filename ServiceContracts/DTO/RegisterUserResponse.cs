namespace ServiceContracts.DTO
{
    public class RegisterUserResponse
    {
        public string? Code { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public object? Data { get; set; }
    }
}
