using GymManagement.BLL.ViewModels.Trainers;

namespace GymManagement.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct);
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct);
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct);
        Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct);
        Task<bool> UpdateTrainerAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct);
        Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct);
    }
}
