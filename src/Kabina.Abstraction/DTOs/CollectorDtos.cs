namespace Kabina.Abstraction.DTOs;

public record CollectorEarningsDto(decimal TotalEarnings, int CompletedJobsCount);

public record CollectorReviewSummaryDto(double AverageScore, int TotalReviews, List<ReviewCommentDto> RecentComments);

public record ReviewCommentDto(int Score, string? Comment, DateTime CreatedAtUtc);
