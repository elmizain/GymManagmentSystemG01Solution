using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.Repositories.Interfaces;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels;

namespace GymManagmentSystemG01.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessioinRepository;
        private readonly IPlanRepository _planRepository;

        public AnalyticsService(IGenericRepository<Member> memberRepository, IGenericRepository<Trainer> trainerRepository, IGenericRepository<Session> sessioinRepository,IPlanRepository planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessioinRepository = sessioinRepository;
            _planRepository = planRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans = await _planRepository.GetAllAsync(p => p.IsActive, ct);
            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.MemberSubscriptions.Any(s=>s.StartDate <= now && s.EndDate > now),ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await _sessioinRepository.CountAsync(s=>s.StartDate > now, ct),
                OngoingSessions = await _sessioinRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
                CompletedSessions = await _sessioinRepository.CountAsync(s => s.EndDate <= now, ct),
               
            };
        }
    }
}
