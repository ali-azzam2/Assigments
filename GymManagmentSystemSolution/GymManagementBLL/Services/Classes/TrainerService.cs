using AutoMapper;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using GymManagementSystemBLL.Services.Interfaces;

namespace GymManagementSystemBLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                if (IsEmailExists(createdTrainer.Email, 0) || IsPhoneExists(createdTrainer.Phone, 0)) return false;

                var trainer = _mapper.Map<Trainer>(createdTrainer);
                _unitOfWork.GetRepository<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (Trainers is null || !Trainers.Any()) return [];

            var TrainersViewModels = _mapper.Map<IEnumerable<TrainerViewModel>>(Trainers);
            return TrainersViewModels;
        }

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null) return null;

            return _mapper.Map<TrainerViewModel>(trainer);
        }
        public TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null) return null;

            return _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }
        public bool RemoveTrainer(int trainerId)
        {
            var Repo = _unitOfWork.GetRepository<Trainer>();
            var trainer = Repo.GetById(trainerId);
            if (trainer is null || HasActiveSessions(trainerId)) return false;
            Repo.Delete(trainer);
            return _unitOfWork.SaveChanges() > 0;
        }

        public bool UpdateTrainerDetails(TrainerToUpdateViewModel updatedTrainer, int trainerId)
        {
            var Repo = _unitOfWork.GetRepository<Trainer>();
            var trainer = Repo.GetById(trainerId);

            if (trainer is null || IsEmailExists(updatedTrainer.Email, trainerId) || IsPhoneExists(updatedTrainer.Phone, trainerId)) return false;

            _mapper.Map(updatedTrainer, trainer);
            Repo.Update(trainer);
            return _unitOfWork.SaveChanges() > 0;
        }

        #region Helper Methods

        private bool IsEmailExists(string email, int id)
        {
            var existing = _unitOfWork.GetRepository<Member>().GetAll(
                m => m.Email == email && m.Id != id).Any();
            return existing;
        }

        private bool IsPhoneExists(string phone, int id)
        {
            var existing = _unitOfWork.GetRepository<Member>().GetAll(
                m => m.Phone == phone && m.Id != id).Any();
            return existing;
        }

        private bool HasActiveSessions(int Id)
        {
            var activeSessions = _unitOfWork.GetRepository<Session>().GetAll(
               s => s.TrainerId == Id && s.StartDate > DateTime.Now).Any();
            return activeSessions;
        }
        #endregion
    }
}
