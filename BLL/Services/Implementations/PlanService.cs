using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.Implementations
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _uow;

        public PlanService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<PlanDto>> GetAllAsync()
        {
            var plans = await _uow.Plans.GetAllAsync();
            return plans.Select(Map);
        }

        public async Task<PlanDto?> GetByIdAsync(int id)
        {
            var plan = await _uow.Plans.GetByIdAsync(id);
            return plan is null ? null : Map(plan);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(UpdatePlanDto dto)
        {
            var plan = await _uow.Plans.GetByIdAsync(dto.Id);
            if (plan is null) return (false, "Plan not found.");

            // Business rule: cannot update plan with active memberships
            var hasActive = await _uow.Memberships.ExistsAsync(
                ms => ms.PlanId == dto.Id && ms.EndDate > DateTime.Now);
            if (hasActive)
                return (false, "Cannot update a plan that has active memberships.");

            plan.Description  = dto.Description;
            plan.DurationDays = dto.DurationDays;
            plan.Price        = dto.Price;

            _uow.Plans.Update(plan);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> ToggleActiveAsync(int id)
        {
            var plan = await _uow.Plans.GetByIdAsync(id);
            if (plan is null) return (false, "Plan not found.");

            // Business rule: cannot deactivate plan with active memberships
            if (plan.IsActive)
            {
                var hasActive = await _uow.Memberships.ExistsAsync(
                    ms => ms.PlanId == id && ms.EndDate > DateTime.Now);
                if (hasActive)
                    return (false, "Cannot deactivate a plan with active memberships.");
            }

            plan.IsActive = !plan.IsActive;
            _uow.Plans.Update(plan);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        private static PlanDto Map(Plan p) => new()
        {
            Id           = p.Id,
            Name         = p.Name,
            Description  = p.Description,
            DurationDays = p.DurationDays,
            Price        = p.Price,
            IsActive     = p.IsActive
        };
    }
}
