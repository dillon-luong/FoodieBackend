using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

public class CreatePlaceRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string Name { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 5)]
    public required string Address { get; set; }
}

public class PlaceResponse
{
    [Required]
    public required string Id { get; set; }

    [Required]
    public required string Name { get; set; }

    [Required]
    public required string Address { get; set; }

    [Required]
    public required DateTime CreatedAt { get; set; }

    public static PlaceResponse FromPlace(Place place)
    {
        return new PlaceResponse
        {
            Id = place.Id,
            Name = place.Name,
            Address = place.Address,
            CreatedAt = place.CreatedAt,
        };
    }
}