using GymManagementDAL.Data.Context;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Session> GetAllSessionsWithTrainersAndCateogries()
        {
            return _dbContext.Sessions.Include(X => X.SessionTrainer)
                 .Include(X => X.SessionCategory)
                 .ToList();
        }

        public int GetCountOfBookedSlots(int sessioId)
        {
            return _dbContext.MemberSessions.Count(X => X.SessionId == sessioId);
        }

        public Session? GetSessionByIdWithTrainersAndCateogries(int Id)
        {
            return _dbContext.Sessions.Include(X => X.SessionTrainer)
               .Include(X => X.SessionCategory)
               .FirstOrDefault(X => X.Id == Id);
        }
    }
}
