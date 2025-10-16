using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Entities.Enums;
using GymManagementDAL.Repositories.Classes;
using Microsoft.IdentityModel.Tokens;

namespace GymManagementBLL.Services.Classes
{
    internal class TrainerService : ITrainerService
    {
        private readonly UnitOfWork _unitOfWork;

        public TrainerService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool CreateTrainer(CreateTrainerViewModel createdTrainer)
        {
            try
            {
                if(IsEmailExist(createdTrainer.Email) || IsPhoneExist(createdTrainer.Phone)) return false;
                var trainer = new Trainer
                {
                    Email = createdTrainer.Email,
                    Phone = createdTrainer.Phone,
                    Address = new Address
                    {
                        BuildingNumber = createdTrainer.BuildingNumber,
                        Street = createdTrainer.Street,
                        City = createdTrainer.City,
                    },
                    CreatedAt = DateTime.Now,
                    DateOfBirth = createdTrainer.DateOfBirth,
                    Gender = createdTrainer.Gender,
                    Name = createdTrainer.Name,
                    Specialities = (Specialities)Enum.Parse(typeof(Specialities), createdTrainer.Speciality),
                    UpdatedAt = DateTime.Now,
                };
                _unitOfWork.GetRepository<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }
            
        }

        public bool DeleteTrainer(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null) return false;

            var hasActiveSessions = _unitOfWork.GetRepository<Session>().GetAll(S => S.TrainerId == trainerId && S.EndDate > DateTime.Now).Any();
            if (hasActiveSessions) return false;

            _unitOfWork.GetRepository<Trainer>().Delete(trainer);
            return _unitOfWork.SaveChanges() > 0;
        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            if (Trainers.IsNullOrEmpty()) return [];

            return Trainers.Select(T => new TrainerViewModel
            {
                 Id = T.Id,
                 Name = T.Name,
                 Email = T.Email,
                 Phone = T.Phone,
                 Specialization = T.Specialities.ToString(),
            });
        }

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if(trainer is null) return null;

            return new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}"
            };
        }

        public UpdateTrainerViewModel? GetTrainerToUpdate(int trainerId)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null) return null;

            return new UpdateTrainerViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNumber,
                Speciality = trainer.Specialities.ToString(),
                City = trainer.Address.City,
                Street = trainer.Address.Street,
            };
        }

        public bool UpdateTrainer(int trainerId, UpdateTrainerViewModel updatedTrainer)
        {
            var trainer = _unitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer is null || IsEmailExist(trainer.Email) || IsPhoneExist(trainer.Phone)) return false;

            trainer.Email = updatedTrainer.Email;
            trainer.Phone = updatedTrainer.Phone;
            trainer.Address.BuildingNumber = updatedTrainer.BuildingNumber;
            trainer.Address.Street = updatedTrainer.Street;
            trainer.Address.City = updatedTrainer.City;
            trainer.Specialities = (Specialities)Enum.Parse(typeof(Specialities), updatedTrainer.Speciality)
            trainer.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Trainer>().Update(trainer);
            return _unitOfWork.SaveChanges() > 0;
        }

        #region Helper Methods
        private bool IsEmailExist(string email) => _unitOfWork.GetRepository<Trainer>().GetAll(M => M.Email == email).Any();
        private bool IsPhoneExist(string phone) => _unitOfWork.GetRepository<Trainer>().GetAll(M => M.Phone == phone).Any();
        #endregion
    }
}
