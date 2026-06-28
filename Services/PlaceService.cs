using System.Text.RegularExpressions;

public class PlaceService
{
    private readonly IPlaceRepository _repo;

    public PlaceService(IPlaceRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<Place>> GetAllAsync() => await _repo.GetAllAsync();

    public async Task<Place> GetByIdAsync(string id)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing is null)
            throw new NotFoundException($"Place {id} not found");
        return existing;
    }

    public async Task<Place> CreateAsync(CreatePlaceRequest request, string userId)
    {
        var place = new Place
        {
            Name = request.Name,
            Address = request.Address,
            AddedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.CreateAsync(place);
        return place;
    }

    public async Task<Place> UpdateAsync(CreatePlaceRequest request, string userId, string id)
    {
        var existing = await _repo.GetByIdAsync(id);

        if (existing is null)
            throw new NotFoundException($"Place {id} not found");
        if (userId != existing.AddedByUserId)
            throw new UnauthorizedAccessException("You do not have permission to edit this place");

        existing.Name = request.Name;
        existing.Address = request.Address;

        await _repo.UpdateAsync(id, existing);
        return existing;
    }

    public async Task DeleteAsync(string userId, string id)
    {
        var existing = await _repo.GetByIdAsync(id);

        if (existing is null)
            throw new NotFoundException($"Place {id} not found");
        if (userId != existing.AddedByUserId)
            throw new UnauthorizedAccessException("You do not have permission to delete this place");

        await _repo.DeleteAsync(id);
    }
}