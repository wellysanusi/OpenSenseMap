using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Services
{
    public class SenseBoxCreationService : ISenseBoxCreation
    {
        private readonly HttpClient _httpClient;
        private readonly IOpenSenseMapRequestMapper _requestMapper;
        private readonly IOpenSenseMapResponseMapper _responseMapper;
        private readonly ITokenStore _tokenStore;

        public SenseBoxCreationService(HttpClient httpClient, IOpenSenseMapRequestMapper requestMapper, IOpenSenseMapResponseMapper responseMapper, ITokenStore tokenStore)
        {
            _httpClient = httpClient;
            _requestMapper = requestMapper;
            _responseMapper = responseMapper;
            _tokenStore = tokenStore;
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
    }
}
