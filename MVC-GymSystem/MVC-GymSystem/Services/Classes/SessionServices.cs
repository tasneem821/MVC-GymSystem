using AutoMapper;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Sessions;

namespace MVC_GymSystem.Services.Classes
{
    public class SessionServices : ISessionService
    {
        private readonly ISessionReposatiry _sessionReposatiry;
        private readonly ITrainerReposatiry _trainerReposatiry;
        private readonly IMapper _mapper;

        public SessionServices(
            ISessionReposatiry sessionReposatiry,
            ITrainerReposatiry trainerReposatiry,
            IMapper mapper)
        {
            _sessionReposatiry = sessionReposatiry;
            _trainerReposatiry = trainerReposatiry;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionReposatiry.GetAllSessionsWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionReposatiry.GetSessionWithTrainerByIdAsync(id, ct);
            return session is null ? null : _mapper.Map<SessionViewModel>(session);
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate) return false;
            if (!await _trainerReposatiry.AnyAsync(t => t.Id == model.TrainerId, ct)) return false;

            var session = _mapper.Map<Session>(model);
            return await _sessionReposatiry.AddAsync(session, ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionReposatiry.FirstOrDefaultAsync(s => s.Id == id, ct: ct);
            return session is null ? null : _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate) return false;
            if (!await _trainerReposatiry.AnyAsync(t => t.Id == model.TrainerId, ct)) return false;

            var session = await _sessionReposatiry.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
            if (session is null) return false;

            _mapper.Map(model, session);
            return await _sessionReposatiry.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionReposatiry.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
            if (session is null) return false;

            return await _sessionReposatiry.DeleteAsync(session, ct) > 0;
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainerSelectListAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerReposatiry.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerSelectListViewModel>>(trainers);
        }
    }
}
