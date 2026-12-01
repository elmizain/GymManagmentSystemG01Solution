using GymManagmentSystemG01.Repositories.Interfaces;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.Plans;

namespace GymManagmentSystemG01.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> IPlanService.GetAlPlansAsync(CancellationToken ct = dafault)
        {
            var Plans = await _planRepository.GetAll();

            return Plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                price = p.Price
            }).OrderBy(p=> p.DurationDays);
        }

        public async Task<UpdatePlanViewModel?> IPlanService.GetPlanViewModelAsync(int planId, CancellationToken ct = dafault)
        {
            var plan = await _planRepository.GetPlansById(planId, ct);
            if (plan is null || !plan.IsActive) return null;

            if (await _memberShipRepository.AnyAsync(m => m.PlanId == planId && m.EndDte > DateTime.Now, ct))
                return null;


            return new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.price
            };
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = dafault)
        {
            var plan = await _planRepository.GetPlansById(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await _memberShipRepository.AnyAsync(m => m.PlanId == id && m.EndDte > DateTime.Now, ct))
                return false;

            plan.DurationDays = model.DurationDays;
            plan.price = model.Price;
            plan.Description = model.Description;
            plan.UpdateAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = dafault)
        {
            var plan = await _planRepository.GetPlanById(planId, ct);
            if (plan is null || (await _memberShipRepository.AnyAsync(m => m.PlanId == PlanId && m.EndDte > DateTime.Now, ct)))
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
                
        }

    }
}
