using System.ComponentModel.DataAnnotations;

public class CreateReviewRequest
{
    [Required]
    public required string GooglePlaceId { get; set; }

    [Range(1, 5)]
    [Required]
    public required double Rating { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public List<string>? ItemsOrdered { get; set; }

    public double? TotalPrice { get; set; }
}

public class UpdateReviewRequest
{
    [Range(1, 5)]
    public double? Rating { get; set; }

    [StringLength(100)]
    public string? Notes { get; set; }

    public List<string>? ItemsOrdered { get; set; }

    public double? TotalPrice { get; set; }
}

public class ReviewResponse
{
    public required string Id { get; set; }

    public required string GooglePlaceId { get; set; }
    public required string PlaceName { get; set; }

    public required string UserId { get; set; }
    public required string UserName { get; set; }

    public required double Rating { get; set; }

    public string? Notes { get; set; }

    public List<string>? ItemsOrdered { get; set; }

    public double? TotalPrice { get; set; }

    public required DateTime CreatedAt { get; set; }

    public static ReviewResponse FromReview(Review review, string placeName, string userName)
    {
        return new ReviewResponse
        {
            Id = review.Id,
            GooglePlaceId = review.GooglePlaceId,
            PlaceName = placeName,
            UserId = review.UserId,
            UserName = userName,
            Rating = review.Rating,
            Notes = review.Notes,
            ItemsOrdered = review.ItemsOrdered,
            TotalPrice = review.TotalPrice,
            CreatedAt = review.CreatedAt
        };
    }
}