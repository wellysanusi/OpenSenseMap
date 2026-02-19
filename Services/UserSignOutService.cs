using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;
using System.Text.Json;

namespace Services
{
    public class UserSignOutService : IUserSignOut
    {
        private readonly HttpClient _httpClient;
        private readonly IOpenSenseMapResponseMapper _responseMapper;
        private readonly ITokenStore _tokenStore;

        public UserSignOutService(HttpClient httpClient, IOpenSenseMapResponseMapper responseMapper, ITokenStore tokenStore)
        {
            _httpClient = httpClient;
            _responseMapper = responseMapper;
            _tokenStore = tokenStore;
        }

        public async Task<SignOutUserResponse> SignOutUser(SignOutUserRequest signOutUserRequest)
        {
            if (signOutUserRequest.Email == null)
            {
                return new SignOutUserResponse
                {
                    Code = "EmptyEmail",
                    Message = "Email cannot be blank"
                };
            }

            var token = await _tokenStore.GetToken(signOutUserRequest.Email);

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.opensensemap.org/users/sign-out");
            request.Headers.Add("Authorization", $"Bearer {token}");

            var httpResponse = await _httpClient.SendAsync(request);
            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            ExternalSignOutUserResponse? externalResponse = null;

            try
            {
                externalResponse = JsonSerializer.Deserialize<ExternalSignOutUserResponse>(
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
                return new SignOutUserResponse
                {
                    Code = "EmptyResponse",
                    Message = "OpenSenseMap returned no response body"
                };
            }

            var internalResponse = _responseMapper.Map(externalResponse);
            await _tokenStore.RemoveToken(signOutUserRequest.Email);
            return internalResponse;
        }
    }
}
