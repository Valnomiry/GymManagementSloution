using GymManagement.BLL.ViewModels.Plans;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct);
        Task<PlanViewModel?> GetPlanDetailsAsync(int planId, CancellationToken ct);
        Task<PlanToUpdateViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int planId, PlanToUpdateViewModel model, CancellationToken ct);
        Task<bool> TogglePlanActiveStatusAsync(int planId, CancellationToken ct);
    }
}
