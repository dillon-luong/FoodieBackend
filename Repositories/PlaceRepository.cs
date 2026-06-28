using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class PlaceRepository : IPlaceRepository
{
    private readonly IMongoCollection<Place> _places;

    public PlaceRepository(IMongoClient client, IOptions<MongoDBSettings> settings)
    {
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _places = database.GetCollection<Place>("places");
    }

    public async Task<List<Place>> GetAllAsync() =>
        await _places.Find(_ => true).ToListAsync();

    public async Task<Place?> GetByIdAsync(string id) =>
        await _places.Find(p => p.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Place place) =>
        await _places.InsertOneAsync(place);

    public async Task UpdateAsync(string id, Place place) =>
        await _places.ReplaceOneAsync(p => p.Id == id, place);

    public async Task DeleteAsync(string id) =>
        await _places.DeleteOneAsync(p => p.Id == id);
}