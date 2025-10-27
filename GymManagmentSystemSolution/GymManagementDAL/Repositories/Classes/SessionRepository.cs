using GymManagementDAL.Data.Contexts;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementDAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Session> GetAllSessionWithTrainerAndCategory()
        {
            return _dbContext.Sessions.Include(S => S.Trainer)
                                      .Include(S => S.Category)
                                      .ToList();
        }
        public int GetCountOfBookedSlots(int sessionId) => _dbContext.MemberSessions.Count(s => s.SessionId == sessionId);

        public Session? GetSessionWithTrainerAndCategory(int sessionId)
        {
            return _dbContext.Sessions.Include(S => S.Trainer)
                                      .Include(S => S.Category)
                                      .FirstOrDefault(S => S.Id == sessionId);
                
        }
    }
}
