using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.External.OpenSenseMap.DTO;
using ServiceContracts.External.OpenSenseMap.Mappers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Services
{
    public class SenseBoxRetrievalByIdService : ISenseBoxRetrievalById
    {
        private readonly HttpClient _httpClient;
        private readonly IOpenSenseMapRequestMapper _requestMapper;
        private readonly IOpenSenseMapResponseMapper _responseMapper;

        public SenseBoxRetrievalByIdService(HttpClient httpClient, IOpenSenseMapRequestMapper requestMapper, IOpenSenseMapResponseMapper responseMapper)
        {
            _httpClient = httpClient;
            _requestMapper = requestMapper;
            _responseMapper = responseMapper;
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
