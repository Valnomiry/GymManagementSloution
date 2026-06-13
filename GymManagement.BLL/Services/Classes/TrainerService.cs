using GymManagement.BLL.Services.Interfaces;
using GymManagement.BLL.ViewModels.Trainers;
using GymManagement.DAL.Models;
using GymManagement.DAL.Models.Enums;
using GymManagement.DAL.Repositories.Interfaces;

namespace GymManagement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;

        public TrainerService(
            IGenericRepository<Trainer> trainerRepository,
            IGenericRepository<Session> sessionRepository)
        {
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct: ct);

            return trainers.Select(t => new TrainerViewModel
            {
                Id = t.Id,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Specialties = t.Specialty.ToString()
            }).ToList();
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null) return null;

            return MapToDetailsViewModel(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct)
        {
            var emailExists = await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct);
            var phoneExists = await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct);
            if (emailExists || phoneExists) return false;

            if (!Enum.IsDefined(typeof(Specialty), model.Specialties))
                return false;

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialty = model.Specialties,
                Adress = new Adress
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City
                }
            };

            var count = await _trainerRepository.AddAsync(trainer, ct);
            return count > 0;
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null) return null;

            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                DateOfBirth = trainer.DateOfBirth.ToString("yyyy-MM-dd"),
                Gender = trainer.Gender.ToString(),
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Adress.BuildingNumber,
                Street = trainer.Adress.Street,
                City = trainer.Adress.City,
                Specialties = trainer.Specialty
            };
        }

        public async Task<bool> UpdateTrainerAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null) return false;

            var emailExists = await _trainerRepository.AnyAsync(
                t => t.Id != trainerId && t.Email == model.Email, ct);
            var phoneExists = await _trainerRepository.AnyAsync(
                t => t.Id != trainerId && t.Phone == model.Phone, ct);
            if (emailExists || phoneExists) return false;

            if (!Enum.IsDefined(typeof(Specialty), model.Specialties))
                return false;

            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Adress.BuildingNumber = model.BuildingNumber;
            trainer.Adress.Street = model.Street;
            trainer.Adress.City = model.City;
            trainer.Specialty = model.Specialties;
            trainer.UpdatedAt = DateTime.UtcNow;

            var count = await _trainerRepository.UpdateAsync(trainer, ct);
            return count > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(trainerId, ct);
            if (trainer is null) return false;

            var hasScheduledSessions = await _sessionRepository.AnyAsync(
                s => s.TrainerId == trainerId && s.EndDate > DateTime.UtcNow,
                ct);
            if (hasScheduledSessions) return false;

            var count = await _trainerRepository.DeleteAsync(trainer, ct);
            return count > 0;
        }

        private static TrainerDetailsViewModel MapToDetailsViewModel(Trainer trainer)
        {
            return new TrainerDetailsViewModel
            {
                Name = trainer.Name,
                Specialties = trainer.Specialty.ToString(),
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = $"{trainer.Adress.BuildingNumber} · {trainer.Adress.Street} · {trainer.Adress.City}"
            };
        }
    }
}
