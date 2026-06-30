using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class Review
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("googlePlaceId")]
    public required string GooglePlaceId { get; set; }

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public required string UserId { get; set; }

    [BsonElement("rating")]
    public required double Rating { get; set; }

    [BsonElement("notes")]
    public string? Notes { get; set; }
    // public List<string>? PhotoUrls { get; set; } // S3 keys

    [BsonElement("itemsOrdered")]
    public List<string>? ItemsOrdered { get; set; }

    [BsonElement("totalPrice")]
    public double? TotalPrice { get; set; }

    [BsonElement("visitedAt")]
    public DateTime CreatedAt { get; set; }
}