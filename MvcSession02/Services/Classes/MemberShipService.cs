using AutoMapper;
using GymManagmentSystemG01.Repositories.Interfaces;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.MemberShip;

namespace GymManagmentSystemG01.Services.Classes
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper mapper;

        public MemberShipService(IMemberShipRepository memberShipRepository,IMapper mapper )
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var memberships = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct:ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }
    }


} 
