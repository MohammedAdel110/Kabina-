using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Kabina.Domain.Contracts;
using Kabina.Domain.Exceptions;

namespace Kabina.Services.Implementations;

public class CollectorService : ICollectorService
{
    private readonly IUnitOfWork _uow;

    public CollectorService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<CollectorEarningsDto> GetCollectorEarningsAsync(Guid collectorId, CancellationToken ct = default)
    {
        var collector = await _uow.Collectors.GetByIdAsync(collectorId, ct)
            ?? throw new BusinessRuleViolationException("Collector not found.");

        var statuses = await _uow.PaymentStatuses.ListAllAsync(ct);
        var completedStatus = statuses.First(s => s.Code == "COMPLETED");

        var allTransactions = await _uow.Transactions.ListAllAsync(ct);
        var collectorTransactions = allTransactions
            .Where(t => t.CollectorUserId == collectorId && t.PaymentStatusId == completedStatus.Id)
            .ToList();

        var totalEarnings = collectorTransactions.Sum(t => t.FinalPrice);
        var jobsCount = collectorTransactions.Count;

        return new CollectorEarningsDto(totalEarnings, jobsCount);
    }

    public async Task<CollectorReviewSummaryDto> GetCollectorReviewsAsync(Guid collectorId, CancellationToken ct = default)
    {
        var collector = await _uow.Collectors.GetByIdAsync(collectorId, ct)
            ?? throw new BusinessRuleViolationException("Collector not found.");

        var allRatings = await _uow.Ratings.ListAllAsync(ct);
        var collectorRatings = allRatings
            .Where(r => r.CollectorUserId == collectorId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToList();

        if (!collectorRatings.Any())
        {
            return new CollectorReviewSummaryDto(0, 0, new List<ReviewCommentDto>());
        }

        var averageScore = collectorRatings.Average(r => r.Score);
        var totalReviews = collectorRatings.Count;

        var recentComments = collectorRatings
            .Take(10)
            .Select(r => new ReviewCommentDto(r.Score, r.Comment, r.CreatedAtUtc))
            .ToList();

        return new CollectorReviewSummaryDto(Math.Round(averageScore, 1), totalReviews, recentComments);
    }
}
