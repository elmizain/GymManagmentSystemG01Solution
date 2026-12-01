using GymManagmentSystemG01.Repositories.Interfaces;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.Members;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Reflection.Metadata.Ecma335;

namespace GymManagmentSystemG01.Services.Classes
{
    public class MemberService: IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memberRepository,IActionResultTypeMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var member = await _memberRepository.GetAllAsync(ct);
            var ViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return ViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMemberShipAsync(memberId, now, ct);
            if (member is null) return null;
            var viewModel = _mapper.map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FristOrDefault();

            if (membership is not null)
                viewModel.MemberShipStatus = membership.Status;
            return ViewModel;
        }
    }
}
