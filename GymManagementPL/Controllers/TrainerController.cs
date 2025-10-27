using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementBLL.ViewModels.TrainerViewModel;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementPL.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        #region Get All Member
        public IActionResult Index()
        {
            var Trainers = _trainerService.GetAllTrainers();
            return View(Trainers);
        }
        #endregion

        #region Create Trainer
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]

        public ActionResult Create(CreateTrainerViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInvalid", "Check Data And Missing Fields");
                return RedirectToAction(nameof(Create) , viewModel);

            }
            var Result = _trainerService.CreateTrainer(viewModel);
            if (Result)
            {
                TempData["SuccessMessage"] = "Member Created Successfuly";

            }
            else
            {
                TempData["ErrorMessage"] = "Member Failed To Create , Check Phone And Email";

            }

            return RedirectToAction(nameof(Index));

        }



        #endregion
    }
}
