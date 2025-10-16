using GymManagementBLL.ViewModels.TrainerViewModels;

namespace GymManagementBLL.Services.Interfaces
{
    internal interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        TrainerViewModel? GetTrainerDetails(int trainerId);
        bool CreateTrainer(CreateTrainerViewModel createdTrainer);
        UpdateTrainerViewModel? GetTrainerToUpdate(int trainerId);
        bool UpdateTrainer(int trainerId, UpdateTrainerViewModel updatedTrainer);
        bool DeleteTrainer(int trainerId);

    }
}
