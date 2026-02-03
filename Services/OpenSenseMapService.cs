using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Services
{
    public class OpenSenseMapService : IUserRegistration, IUserAuthentication, IUserSignOut, ISenseBoxCreation, ISenseBoxRetrievalById
    {
        private readonly HttpClient _httpClient;
        private readonly IOpenSenseMapRequestMapper _requestMapper;
        private readonly IOpenSenseMapResponseMapper _responseMapper;
        private readonly ITokenStore _tokenStore;

        public OpenSenseMapService(HttpClient httpClient, IOpenSenseMapRequestMapper requestMapper, IOpenSenseMapResponseMapper responseMapper, ITokenStore tokenStore)
        {
            _httpClient = httpClient;
            _requestMapper = requestMapper;
            _responseMapper = responseMapper;
            _tokenStore = tokenStore;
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

        public async Task<CreateNewSenseBoxResponse> CreateNewSenseBox(CreateNewSenseBoxRequest createNewSenseBoxRequest)
        {
            if (createNewSenseBoxRequest.Email == null)
            {
                return new CreateNewSenseBoxResponse
                {
                    Message = "Email cannot be blank"
                };
            }

            var externalRequest = _requestMapper.Map(createNewSenseBoxRequest);
            var token = await _tokenStore.GetToken(createNewSenseBoxRequest.Email);

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.opensensemap.org/boxes")
            {
                Content = JsonContent.Create(externalRequest, options: jsonOptions)
            };
            request.Headers.Add("Authorization", $"Bearer {token}");

            var httpResponse = await _httpClient.SendAsync(request);
            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            ExternalCreateNewSenseBoxResponse? externalResponse = null;

            try
            {
                externalResponse = JsonSerializer.Deserialize<ExternalCreateNewSenseBoxResponse>(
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
                return new CreateNewSenseBoxResponse
                {
                    Message = "OpenSenseMap returned no response body"
                };
            }

            var internalResponse = _responseMapper.Map(externalResponse);
            return internalResponse;
        }

        public async Task<GetSenseBoxByIdResponse> GetSenseBoxById(GetSenseBoxByIdRequest getSenseBoxByIdRequest)
        {
            var externalRequest = _requestMapper.Map(getSenseBoxByIdRequest);

            var jsonOptions = new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };

            var url = $"https://api.opensensemap.org/boxes/{externalRequest.SenseBoxId}";
            if (!string.IsNullOrEmpty(externalRequest.Format))
            {
                url += $"?format={externalRequest.Format}";
            }

            var request = new HttpRequestMessage(HttpMethod.Get, url)
            {
                Content = JsonContent.Create(externalRequest, options: jsonOptions)
            };
            
            var httpResponse = await _httpClient.SendAsync(request);
            var responseBody = await httpResponse.Content.ReadAsStringAsync();

            ExternalGetSenseBoxByIdResponse? externalResponse = null;

            try
            {
                externalResponse = JsonSerializer.Deserialize<ExternalGetSenseBoxByIdResponse>(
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
                return new GetSenseBoxByIdResponse
                {
                    Message = "OpenSenseMap returned no response body"
                };
            }

            var internalResponse = _responseMapper.Map(externalResponse);
            return internalResponse;
        }
    }
}
