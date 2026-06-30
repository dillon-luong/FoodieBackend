using System.Text.Json.Serialization;

public class GooglePlaceDetails
{
    [JsonPropertyName("id")]
    public required string PlaceId { get; set; }

    [JsonPropertyName("formattedAddress")]
    public required string Address { get; set; }

    [JsonPropertyName("displayName")]
    public required DisplayName Name { get; set; }
}

public class DisplayName
{
    [JsonPropertyName("text")]
    public required string Text { get; set; }

    [JsonPropertyName("languageCode")]
    public required string LanguageCode { get; set; }
}