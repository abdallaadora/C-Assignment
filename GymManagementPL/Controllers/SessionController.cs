using GymManagementBLL.Services.Classes;
using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementPL.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        #region Get All Sessions
        public IActionResult Index()
        {
            var Sessions = _sessionService.GetAllSessions();
            return View(Sessions);
        }
        #endregion

        #region Get Session Details
        public ActionResult Details(int id) {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(nameof(Index));
            }
            var Session = _sessionService.GetSessionByID(id);
            if (Session is null)
            {
                TempData["ErrorMessage"] = "Can Not Found Session";
                return RedirectToAction(nameof(Index));


            }

            return View(Session);
        }

        #endregion

        #region Create Session
        public ActionResult Create()
        {
            LoadTrainersDropDown();
            LoadCategoriesDropDown();
            return View();
        }

        [HttpPost]
        public ActionResult Create(CreateSessionViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                LoadTrainersDropDown();
                LoadCategoriesDropDown();
                return View(viewModel);
            }

            var Result = _sessionService.CreateSession(viewModel);

            if (Result)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
            }
            else
            {

                TempData["ErrorMessage"] = "Session Failed To Create";
                LoadTrainersDropDown();
                LoadCategoriesDropDown();
                return View(viewModel);
            }
            return RedirectToAction(nameof(Index));

        }
        #endregion

        #region Edit Session
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(nameof(Index));
            }
            var Session = _sessionService.GetSessionToUpdate(id);
            if (Session is null)
            {
                TempData["ErrorMessage"] = "Can Not Found Session";
                return RedirectToAction(nameof(Index));


            }
            LoadTrainersDropDown();
            return View(Session);
        }

        [HttpPost]
        public ActionResult Edit([FromRoute] int id , UpdateSessionViewModel updateSession)
        {
            if (!ModelState.IsValid)
            {
                LoadTrainersDropDown();
              
                return View(updateSession);
            }

            var Result = _sessionService.UpdateSession(updateSession, id);

            if (Result)
            {
                TempData["SuccessMessage"] = "Session Updated Successfully";
            }
            else
            {

                TempData["ErrorMessage"] = "Session Failed To Update";
                LoadTrainersDropDown();
               
                return View(updateSession);
            }
            return RedirectToAction(nameof(Index));


        }

        #endregion

        #region Delete Session

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Session Id";
                return RedirectToAction(nameof(Index));
            }
            var Session = _sessionService.GetSessionByID(id);
            if (Session is null)
            {
                TempData["ErrorMessage"] = "Can Not Found Session";
                return RedirectToAction(nameof(Index));


            }
            ViewBag.SessionId = id;
            return View();
        }
        [HttpPost]
        public ActionResult DeleteConfirmed(int id)
        {
            var Result = _sessionService.RemoveSession(id);


            if (Result)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            }
            else
            {

                TempData["ErrorMessage"] = "Session Failed To Delete";
          
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Helpers

        private void LoadTrainersDropDown()
        {
            var Categories = _sessionService.GetAllGategoriesForDropDown();
            ViewBag.Categories = new SelectList(Categories, "Id", "Name");

            var Trainers = _sessionService.GetAllTrainersForDropDown();
            ViewBag.Trainers = new SelectList(Trainers, "Id", "Name");
        }
        private void LoadCategoriesDropDown()
        {
            var Categories = _sessionService.GetAllGategoriesForDropDown();
            ViewBag.Categories = new SelectList(Categories, "Id", "Name");

            var Trainers = _sessionService.GetAllTrainersForDropDown();
            ViewBag.Trainers = new SelectList(Trainers, "Id", "Name");
        }
        #endregion
    }
}
