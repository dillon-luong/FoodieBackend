public interface IReviewRepository
{
    Task<List<Review>> GetAllAsync();
    Task<Review?> GetByIdAsync(string id);
    Task<List<Review>> GetByPlaceIdAsync(string placeId);
    Task<List<Review>> GetByUserIdAsync(string userId);
    Task CreateAsync(Review review);
    Task UpdateAsync(string id, Review review);
    Task DeleteAsync(string id);
}