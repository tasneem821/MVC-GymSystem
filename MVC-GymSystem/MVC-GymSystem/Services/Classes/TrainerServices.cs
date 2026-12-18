using AutoMapper;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Trainers;

namespace MVC_GymSystem.Services.Classes
{
    public class TrainerServices:ITrainerServices
    {
        private readonly ITrainerReposatiry _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerServices(ITrainerReposatiry trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModels>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModels>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerWithSessionsAsync(trainerId, ct);
            if (trainer is null) return null;

            return _mapper.Map<Trainer, TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct)) return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct)) return false;

            var trainer = _mapper.Map<Trainer>(model);
            var result = await _trainerRepository.AddAsync(trainer, ct);
            return result > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int trainerId, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null) return false;

            if (await _trainerRepository.AnyAsync(t => t.Id != trainerId && t.Email == model.Email, ct)) return false;
            if (await _trainerRepository.AnyAsync(t => t.Id != trainerId && t.Phone == model.Phone, ct)) return false;

            _mapper.Map(model, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetTrainerWithSessionsAsync(trainerId, ct);
            if (trainer is null) return false;

            var now = DateTime.Now;
            if (trainer.Session != null && trainer.Session.Any(s => s.StartDate > now))
                return false;

            var tracked = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (tracked is null) return false;

            return await _trainerRepository.DeleteAsync(tracked, ct) > 0;
        }
    }
}
