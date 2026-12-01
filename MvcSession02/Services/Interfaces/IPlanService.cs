using GymManagmentSystemG01.ViewModels.Plans;

namespace GymManagmentSystemG01.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAlPlansAsync(CancellationToken ct = dafault);
        Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int planId, CancellationToken ct = dafault);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = dafault);
    }

}
