using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewRepository(IMongoClient client, IOptions<MongoDBSettings> settings)
    {
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _reviews = database.GetCollection<Review>("reviews");

        // indexes
        var placeIndex = new CreateIndexModel<Review>(
            Builders<Review>.IndexKeys.Ascending(r => r.GooglePlaceId));
        var userIndex = new CreateIndexModel<Review>(
            Builders<Review>.IndexKeys.Ascending(r => r.UserId));

        _reviews.Indexes.CreateMany([placeIndex, userIndex]);
    }

    public async Task CreateAsync(Review review) =>
        await _reviews.InsertOneAsync(review);

    public async Task DeleteAsync(string id) =>
        await _reviews.DeleteOneAsync(r => r.Id == id);

    public async Task<List<Review>> GetAllAsync() =>
        await _reviews.Find(_ => true).ToListAsync();

    public async Task<Review?> GetByIdAsync(string id) =>
        await _reviews.Find(r => r.Id == id).FirstOrDefaultAsync();

    public async Task<List<Review>> GetByPlaceIdAsync(string placeId) =>
        await _reviews.Find(r => r.GooglePlaceId == placeId).ToListAsync();

    public async Task<List<Review>> GetByUserIdAsync(string userId) =>
        await _reviews.Find(r => r.UserId == userId).ToListAsync();

    public async Task UpdateAsync(string id, Review review) =>
        await _reviews.ReplaceOneAsync(r => r.Id == id, review);
}