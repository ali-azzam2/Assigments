using AutoMapper;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using GymManagementSystemBLL.ViewModels.SessionViewModels;


namespace GymManagementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAllSessionWithTrainerAndCategory();
            if (!Sessions.Any()) return [];

            var MappedSessions = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(Sessions); 
            foreach(var session in MappedSessions) 
                session.AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id);            
            return MappedSessions;   
        }

        public SessionViewModel? GetSessionById(int sessionId)
        {
            var session = _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(sessionId);
            if (session is null) return null;

            var mappedSession = _mapper.Map<Session, SessionViewModel>(session);
            mappedSession.AvailableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(sessionId); 
            return mappedSession;
        }
        public bool CreateSession(CreateSessionViewModel createdSession)
        {
            // Check if the trainer and category exists and the date is valid
            try
            {
                if (!IsTrainerExist(createdSession.TrainerId) || !IsCategoryExist(createdSession.CategoryId)) return false;
                if (!IsValidDate(createdSession.StartDate, createdSession.EndDate)) return false;

                if (createdSession.Capacity < 0 || createdSession.Capacity > 25) return false;

                var session = _mapper.Map<Session>(createdSession);
                _unitOfWork.GetRepository<Session>().Add(session);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch(Exception ex) 
            {
                Console.WriteLine($"Create Session Failed : {ex}");
                return false;
            }
        }
        public UpdateSessionViewModel? GetSessionToUpdate(int sessionId)
        {
            var session = _unitOfWork.SessionRepository.GetById(sessionId);
            if (!IsSessionAvailableForUpdating(session)) return null;

            return _mapper.Map<Session, UpdateSessionViewModel>(session!);
          
        }

        public bool UpdateSession(UpdateSessionViewModel updatedSession, int sessionId)
        {
            try
            {
                var session = _unitOfWork.SessionRepository.GetById(sessionId);
                //Check
                if (!IsSessionAvailableForUpdating(session)) return false;
                if (!IsTrainerExist(updatedSession.TrainerId)) return false;
                if (!IsValidDate(updatedSession.StartDate, updatedSession.EndDate)) return false;

                _mapper.Map(updatedSession, session);
                session!.UpdatedAt = DateTime.Now;

                _unitOfWork.SessionRepository.Update(session);
                return _unitOfWork.SaveChanges() > 0;

            }catch(Exception ex)
            {
                Console.WriteLine($"Update Session is Failed : {ex}");
                return false;
            }
        }

        public bool DeleteSession(int sessionId)
        {
            try
            {
                var session = _unitOfWork.SessionRepository.GetById(sessionId);
                if (!IsSessionAvailableForDeleting(session)) return false;

                _unitOfWork.SessionRepository.Delete(session!);
                return _unitOfWork.SaveChanges() > 0;
            } 
            catch (Exception ex) {
                Console.WriteLine($"Delete Session is Failed : {ex}");
                return false;
            }
        }
        public IEnumerable<TrainerSelectViewModel> GetTrainersForDropDown()
        {
            var Trainers = _unitOfWork.GetRepository<Trainer>().GetAll();
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(Trainers);
        }

        public IEnumerable<CategorySelectViewModel> GetCategoriesForDropDown()
        {
            var Categories = _unitOfWork.GetRepository<Category>().GetAll();
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(Categories);
        }

        #region Helper Methods
        private bool IsSessionAvailableForUpdating(Session? session)
        {
            // If the session is started
            if(session is null || session.StartDate <= DateTime.Now) return false;

            bool hasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (hasActiveBooking) return false;

            return true;
        }
        private bool IsSessionAvailableForDeleting(Session? session)
        {
            if (session is null) return false;
            // If the session is started and not ended
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;

            bool hasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (hasActiveBooking) return false;

            return true;
        }
        private bool IsTrainerExist(int trainerId) => _unitOfWork.GetRepository<Trainer>().GetById(trainerId) is not null;

        private bool IsCategoryExist(int categoryId) => _unitOfWork.GetRepository<Category>().GetById(categoryId) is not null;

        private bool IsValidDate(DateTime startDate, DateTime endDate) =>  startDate < endDate;

     






        #endregion
    }
}
