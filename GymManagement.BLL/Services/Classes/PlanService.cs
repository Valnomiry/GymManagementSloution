using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Plans;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.Models;

namespace GymManagement.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IGenericRepository<MemberShip> _memberShipRepository;

        public PlanService(
            IGenericRepository<Plan> planRepository,
            IGenericRepository<MemberShip> memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct: ct);

            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            }).ToList();
        }

        public async Task<PlanViewModel?> GetPlanDetailsAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);
            if (plan is null) return null;

            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive
            };
        }

        public async Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);
            if (plan is null) return null;

            return new PlanToUpdateViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
        }

        public async Task<bool> UpdatePlanAsync(int planId, PlanToUpdateViewModel model, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);
            if (plan is null) return false;

            if (!string.Equals(plan.Name, model.Name, StringComparison.Ordinal))
                return false;

            if (await HasActiveMembershipsAsync(planId, ct))
                return false;

            plan.Description = model.Description;
            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.UpdatedAt = DateTime.UtcNow;

            var count = await _planRepository.UpdateAsync(plan, ct);
            return count > 0;
        }

        public async Task<bool> TogglePlanActiveStatusAsync(int planId, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(planId, ct);
            if (plan is null) return false;

            if (plan.IsActive && await HasActiveMembershipsAsync(planId, ct))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            var count = await _planRepository.UpdateAsync(plan, ct);
            return count > 0;
        }

        private Task<bool> HasActiveMembershipsAsync(int planId, CancellationToken ct)
        {
            return _memberShipRepository.AnyAsync(
                m => m.PlanId == planId && m.EndDate > DateTime.UtcNow,
                ct);
        }
    }
}
