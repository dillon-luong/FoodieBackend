using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver.GeoJsonObjectModel;

public class Place
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = null!;

    [BsonElement("name")]
    public required string Name { get; set; }
    [BsonElement("address")]
    public required string Address { get; set; }
    // public GeoJsonPoint<GeoJson2DGeographicCoordinates>? Location { get; set; }  // for "near me"
    [BsonElement("addedByUserId")]
    public required string AddedByUserId { get; set; }
    // public User? User { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; }
}