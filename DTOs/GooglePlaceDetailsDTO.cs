public class GooglePlaceDetailsResponse
{
    public string PlaceId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;

    public static GooglePlaceDetailsResponse FromPlaceDetails(GooglePlaceDetails details)
    {
        return new GooglePlaceDetailsResponse
        {
            PlaceId = details.PlaceId,
            Name = details.Name.Text,
            Address = details.Address
        };
    }
}