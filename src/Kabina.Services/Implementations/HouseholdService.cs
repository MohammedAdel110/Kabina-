using Kabina.Abstraction.DTOs;
using Kabina.Abstraction.Services;
using Kabina.Domain.Contracts;
using Kabina.Domain.Exceptions;

namespace Kabina.Services.Implementations;

public class HouseholdService : IHouseholdService
{
    private readonly IUnitOfWork _uow;

    public HouseholdService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<HouseholdImpactDto> GetHouseholdImpactAsync(Guid householdId, CancellationToken ct = default)
    {
        var household = await _uow.Users.GetByIdAsync(householdId, ct)
            ?? throw new BusinessRuleViolationException("Household not found.");

        var statuses = await _uow.JobStatuses.ListAllAsync(ct);
        var completedStatus = statuses.First(s => s.Code == "COMPLETED");

        var allJobs = await _uow.Jobs.ListAllAsync(ct);
        
        var householdCompletedJobs = allJobs
            .Where(j => j.JobStatusId == completedStatus.Id)
            // Note: In our current domain model, Job connects to PickupRequest, which connects to Household
            .ToList();

        // In a real optimized system, we would do this via SQL JOINs
        var allRequests = await _uow.PickupRequests.ListAllAsync(ct);
        var householdRequestsIds = allRequests
            .Where(r => r.HouseholdUserId == householdId)
            .Select(r => r.Id)
            .ToHashSet();

        var completedJobsForHousehold = householdCompletedJobs
            .Where(j => householdRequestsIds.Contains(j.PickupRequestId))
            .ToList();

        var totalWeight = completedJobsForHousehold.Sum(j => j.ActualWeightKg ?? 0m);
        var totalPoints = (int)(totalWeight * 10); // Simple gamification: 10 points per Kg

        return new HouseholdImpactDto(totalWeight, totalPoints);
    }
}
