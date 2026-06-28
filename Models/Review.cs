using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public required string Id { get; set; }
    public required string PlaceId { get; set; }
    // public Place? Place { get; set; }
    public required string UserId { get; set; }
    // public User? User { get; set; }

    [Range(1, 5)] public double Rating { get; set; }
    public string? Notes { get; set; }
    public List<string>? PhotoUrls { get; set; } // S3 keys
    public List<string>? ItemsOrdered { get; set; }
    public int? NumPeople { get; set; }
    public double? TotalPrice { get; set; }
    public DateTime VisitedAt { get; set; }
}