using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.Services.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();

        SessionViewModel? GetSessionByID(int id);

        bool CreateSession(CreateSessionViewModel createSession);

        UpdateSessionViewModel? GetSessionToUpdate(int sessionId); 

        bool UpdateSession(UpdateSessionViewModel updateSession , int sessionId);

        bool RemoveSession(int sessionId);

        IEnumerable<TrainerSelectViewModel> GetAllTrainersForDropDown();

        IEnumerable<CategorySelectViewModel> GetAllGategoriesForDropDown();


    }
}
