using AutoMapper;
using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.Repositories.Interfaces;
using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels.TraierViewModel;

namespace GymManagmentSystemG01.Services.Classes
{
    public class TrainerService : ITrainerService
    {

        private readonly ITrainerRepository _trainerRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;


        public TrainerService(ITrainerRepository trainerRepository, ISessionRepository sessionRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!IsOldEnough)
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;


            var trainer = Mapper.Map<Trainer>(model);
            Trainer.HireDate = DateTime.Now;

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var Trainer = await _trainerRepository.FristOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return Trainer is null ? null : Mapper.Map<TrainerViewModel>(Trainer);
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct: ct);
            return Mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FristOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : Mapper.Map<TrainerToUpdateViewModel>(trainer);
        }
        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FristOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null) return false;

            if (await _sessionRepository.AnyAsync(s => s.TrainerId == trainerId, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {

            var trainer = await _trainerRepository.FristOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null) return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != trainerId, ct))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != trainerId, ct))
                return false;
            Mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.UtcNow;

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

    }
}
