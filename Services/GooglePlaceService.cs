using System.Net;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson.Serialization.Serializers;

public class GooglePlaceService
{


    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string BaseUrl = "https://places.googleapis.com/v1";

    public GooglePlaceService(HttpClient httpClient, IOptions<GoogleSettings> settings)
    {
        _httpClient = httpClient;
        _apiKey = settings.Value.ApiKey;
    }

    public async Task<GooglePlaceDetailsResponse> GetPlaceDetailsAsync(string placeId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, BaseUrl + "/places/" + placeId);
        request.Headers.Add("X-Goog-Api-Key", _apiKey);
        request.Headers.Add("X-Goog-FieldMask", "id,formattedAddress,displayName");

        var response = await _httpClient.SendAsync(request);

        // place doesn't exist
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new NotFoundException($"Google Place {placeId} not found");
        // something else went wrong (bad key, quota exceeded, server error)
        if (!response.IsSuccessStatusCode)
            throw new ExternalServiceException($"Google Places API error: {response.StatusCode}");

        var data = await response.Content.ReadFromJsonAsync<GooglePlaceDetails>()
            ?? throw new ExternalServiceException("Google Places API returned empty response");

        return GooglePlaceDetailsResponse.FromPlaceDetails(data);
    }
}

