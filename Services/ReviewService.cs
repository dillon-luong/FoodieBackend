using System.Text.RegularExpressions;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepo;
    private readonly IPlaceRepository _placeRepo;
    private readonly IUserRepository _userRepo;

    public ReviewService(IReviewRepository reviewRepo, IPlaceRepository placeRepo, IUserRepository userRepo)
    {
        _reviewRepo = reviewRepo;
        _placeRepo = placeRepo;
        _userRepo = userRepo;
    }

    public async Task<List<ReviewResponse>> GetAllAsync()
    {
        var reviews = await _reviewRepo.GetAllAsync();
        var tasks = reviews.Select(async r =>
        {
            var place = await _placeRepo.GetByIdAsync(r.PlaceId)
                ?? throw new NotFoundException($"Place {r.PlaceId} not found");

            var user = await _userRepo.GetByIdAsync(r.UserId)
                ?? throw new NotFoundException($"User {r.UserId} not found");

            return ReviewResponse.FromReview(r, place.Name, user.Username);
        });

        return (await Task.WhenAll(tasks)).ToList();
    }

    public async Task<ReviewResponse> GetByIdAsync(string id)
    {

        var existing = await _reviewRepo.GetByIdAsync(id);
        if (existing is null)
            throw new NotFoundException($"Review {id} not found");

        var place = await _placeRepo.GetByIdAsync(existing.PlaceId)
            ?? throw new NotFoundException($"Place {existing.PlaceId} not found");

        var user = await _userRepo.GetByIdAsync(existing.UserId)
            ?? throw new NotFoundException($"User {existing.UserId} not found");

        return ReviewResponse.FromReview(existing, place.Name, user.Username);
    }

    public async Task<ReviewResponse> CreateAsync(CreateReviewRequest request, string userId)
    {
        var place = await _placeRepo.GetByIdAsync(request.PlaceId)
            ?? throw new NotFoundException($"Place {request.PlaceId} not found");

        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new NotFoundException($"User {userId} not found");

        var review = new Review
        {
            PlaceId = request.PlaceId,
            UserId = userId,
            Rating = request.Rating,
            Notes = request.Notes,
            ItemsOrdered = request.ItemsOrdered,
            TotalPrice = request.TotalPrice,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepo.CreateAsync(review);
        return ReviewResponse.FromReview(review, place.Name, user.Username);
    }

    public async Task<ReviewResponse> UpdateAsync(UpdateReviewRequest request, string userId, string id)
    {
        var existing = await _reviewRepo.GetByIdAsync(id);

        if (existing is null)
            throw new NotFoundException($"Review {id} not found");
        if (userId != existing.UserId)
            throw new UnauthorizedException("You do not have permission to edit this Review");

        existing.Rating = request.Rating ?? existing.Rating;
        existing.Notes = request.Notes ?? existing.Notes;
        existing.ItemsOrdered = request.ItemsOrdered ?? existing.ItemsOrdered;
        existing.TotalPrice = request.TotalPrice ?? existing.TotalPrice;

        await _reviewRepo.UpdateAsync(id, existing);

        var place = await _placeRepo.GetByIdAsync(existing.PlaceId)
        ?? throw new NotFoundException($"Place {existing.PlaceId} not found");

        var user = await _userRepo.GetByIdAsync(existing.UserId)
            ?? throw new NotFoundException($"User {existing.UserId} not found");

        return ReviewResponse.FromReview(existing, place.Name, user.Username);
    }

    public async Task DeleteAsync(string userId, string id)
    {
        var existing = await _reviewRepo.GetByIdAsync(id);

        if (existing is null)
            throw new NotFoundException($"Review {id} not found");
        if (userId != existing.UserId)
            throw new UnauthorizedException("You do not have permission to delete this Review");

        await _reviewRepo.DeleteAsync(id);
    }
}