using GymManagementBLL.Services.Interfaces;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using GymManagementSystemBLL.ViewModels.AnalyticsViewModels;
using Member = GymManagementDAL.Entities.Member;

namespace GymManagementBLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public AnalyticsViewModel GetAnalyticsData()
        {
            var Sessions = _unitOfWork.SessionRepository.GetAll();
            return new AnalyticsViewModel
            {
                TotalMembers = _unitOfWork.GetRepository<MemberShip>().GetAll(M => M.Status == "Active").Count(),
                ActiveMembers = _unitOfWork.GetRepository<Member>().GetAll().Count(),
                TotalTrainers = _unitOfWork.GetRepository<Trainer>().GetAll().Count(),
                CompletedSessions = Sessions.Count(S => S.EndDate <= DateTime.Now),
                OngoingSessions = Sessions.Count(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now),
                UpcomingSessions = Sessions.Count(S => S.StartDate > DateTime.Now)
            };
        }
    }
}
