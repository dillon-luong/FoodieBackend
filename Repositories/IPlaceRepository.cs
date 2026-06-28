public interface IPlaceRepository
{
    Task<List<Place>> GetAllAsync();
    Task<Place?> GetByIdAsync(string id);
    Task CreateAsync(Place place);
    Task UpdateAsync(string id, Place place);
    Task DeleteAsync(string id);
}