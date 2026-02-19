using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Services
{
    public class UserRegistrationService : IUserRegistration
    {
        private readonly HttpClient _httpClient;
        private readonly IOpenSenseMapRequestMapper _requestMapper;
        private readonly IOpenSenseMapResponseMapper _responseMapper;

        public UserRegistrationService(HttpClient httpClient, IOpenSenseMapRequestMapper requestMapper, IOpenSenseMapResponseMapper responseMapper)
        {
            _httpClient = httpClient;
            _requestMapper = requestMapper;
            _responseMapper = responseMapper;
        }

        public async Task<RegisterUserResponse> RegisterUser(RegisterUserRequest registerUserRequest)
        {
            var externalRequest = _requestMapper.Map(registerUserRequest);

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var httpResponse = await _httpClient.PostAsJsonAsync("https://api.opensensemap.org/users/register", externalRequest, jsonOptions);
            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            ExternalRegisterUserResponse? externalResponse = null;

            try
            {
                externalResponse = JsonSerializer.Deserialize<ExternalRegisterUserResponse>(
                    responseBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch
            {
            }

            if (externalResponse == null)
            {
                return new RegisterUserResponse
                {
                    Code = "EmptyResponse",
                    Message = "OpenSenseMap returned no response body"
                };
            }

            return _responseMapper.Map(externalResponse);
        }
    }
}
