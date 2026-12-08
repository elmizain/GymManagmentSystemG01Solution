using AutoMapper;
using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.Repositories.Interfaces;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.MemberShip;

namespace GymManagmentSystemG01.Services.Classes
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberShipService(IMemberShipRepository memberShipRepository,IMapper mapper,IPlanRepository planRepository,IMemberRepository memberRepository)
        {
            _memberShipRepository = memberShipRepository;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct = default)
        {
            var noe = DatreTime.Now;
            var membership = await _memberShipRepository.FristOrDefaultAsync(m => m.MemberId == memberId && m.StartDate <= now && m.EndDate > now, tracking: true, ct: ct);

            if(membership is null) return false;

            int affected;

            if(membership.StartDate > now)
            {
                affected = await _memberShipRepository.DeleteAsync(membership, ct);
            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;

                affected = await _memberShipRepository.UpdateAsync(ct);
            }

            return affected > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct))
                return false;

            var plan = await _planRepository.GetPlanById(model.PlanId, ct);

            if (plan is null || !plan.IsActive)
                return false;

            var now = DateTime.Now;

            var startDate = model.StartDate ?? now;

            if (startDate.Date < now.Date)
                return false;

            var latestEndDate = await _memberShipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);


           if (latestEndDate.HasValue && startDate < latestEndDate.value)
                startDate = latestEndDate.value;

            var entity = new MemberShip
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };

            return await _memberShipRepository.AddAsync(entity, ct) > 0;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var memberships = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct:ct);

            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var members =await _memberRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAll(predicate => p.IsActive, ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }


} 
