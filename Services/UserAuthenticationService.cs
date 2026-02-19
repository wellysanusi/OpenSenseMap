using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Services
{
    public class UserAuthenticationService : IUserAuthentication
    {
        private readonly HttpClient _httpClient;
        private readonly IOpenSenseMapRequestMapper _requestMapper;
        private readonly IOpenSenseMapResponseMapper _responseMapper;
        private readonly ITokenStore _tokenStore;

        public UserAuthenticationService(HttpClient httpClient, IOpenSenseMapRequestMapper requestMapper, IOpenSenseMapResponseMapper responseMapper, ITokenStore tokenStore)
        {
            _httpClient = httpClient;
            _requestMapper = requestMapper;
            _responseMapper = responseMapper;
            _tokenStore = tokenStore;
        }

        public async Task<SignInUserResponse> SignInUser(SignInUserRequest signInUserRequest)
        {
            var externalRequest = _requestMapper.Map(signInUserRequest);

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var httpResponse = await _httpClient.PostAsJsonAsync("https://api.opensensemap.org/users/sign-in", externalRequest, jsonOptions);
            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            ExternalSignInUserResponse? externalResponse = null;

            try
            {
                externalResponse = JsonSerializer.Deserialize<ExternalSignInUserResponse>(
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
                return new SignInUserResponse
                {
                    Code = "EmptyResponse",
                    Message = "OpenSenseMap returned no response body"
                };
            }

            var internalResponse = _responseMapper.Map(externalResponse);

            if (signInUserRequest.Email != null && internalResponse.Token != null)
            {
                await _tokenStore.StoreToken(signInUserRequest.Email, internalResponse.Token);
            }

            return internalResponse;
        }
    }
}
