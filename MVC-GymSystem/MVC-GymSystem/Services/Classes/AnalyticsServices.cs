using AutoMapper.Execution;
using MVC_GymSystem.Entities;

using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Analytics;

namespace MVC_GymSystem.Services.Classes
{
    public class AnalyticsServices : IAnalyticsServices
    {
        private readonly IGenericReposatiry<Entities.Member> memberRepo;
        private readonly IGenericReposatiry<Trainer> trainerRepo;
        private readonly IGenericReposatiry<Session> sessionRepo;
        private readonly IGenericReposatiry<Plans> plansRepo;

        public AnalyticsServices(IGenericReposatiry<MVC_GymSystem.Entities.Member> memberRepo, 
            IGenericReposatiry<Trainer> TrainerRepo
            ,IGenericReposatiry<Session> SessionRepo
            ,IGenericReposatiry<Plans> PlansRepo)
                {
            this.memberRepo = memberRepo;
            trainerRepo = TrainerRepo;
            sessionRepo = SessionRepo;
            plansRepo = PlansRepo;
        }
        public async Task<AnalyticsViewModel> GetData(CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            return new AnalyticsViewModel()
            {
                TotalMembers = await memberRepo.CountAsync(ct: ct),
                TotalTrainers = await trainerRepo.CountAsync(ct: ct),
                ActiveMembers = await memberRepo.CountAsync(m => m.MemberSubscription.Any(ms => ms.StartDate <= now && ms.EndDate > now), ct),
                ActivePlans = await plansRepo.CountAsync(p => p.IsActive),
                CompletedSessions = await sessionRepo.CountAsync(s => s.EndDate < now, ct),
                UpcomingSessions = await sessionRepo.CountAsync(s => s.StartDate > now, ct),
                OngoingSessions = await sessionRepo.CountAsync(s => s.StartDate < now && s.EndDate > now, ct)
            };

        }
    }
}
