using GymManagementBLL.Services.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagementPL.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        #region Get All Plans
        public IActionResult Index()
        {
            var Plans = _planService.GetAllPlans();
            return View(Plans);
        }
        #endregion

        #region Get Plan Details
        public ActionResult Details(int id){
            if(id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var Plan = _planService.GetPlanDetails(id);
            if (Plan is null) { 
                TempData["ErrorMessage"] = "Can Not Found Plan";
                return RedirectToAction(nameof(Index));


            }

            return View(Plan);
        }

        #endregion

        #region Edit Plan
        public ActionResult Edit(int id) {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid Plan Id";
                return RedirectToAction(nameof(Index));
            }
            var Plan = _planService.GetPlanToUpdate(id);
            if (Plan is null)
            {
                TempData["ErrorMessage"] = "Can Not Update Plan Because It's Have Active Member";
                return RedirectToAction(nameof(Index));


            }

            return View(Plan);
        }
        [HttpPost]
        public ActionResult Edit([FromRoute] int id , UpdatePlanViewModel updatePlan)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check Data Validation");
                return View(updatePlan); ;
            }

            var Result = _planService.UpdatePlan(id , updatePlan);

            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Is Updated Successfully";
            }
            else
            {

                TempData["ErrorMessage"] = "Plan Failed To Update";

            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Plan
        [HttpPost]
        public ActionResult Activate(int id)
        {
            var Result = _planService.ToggleStatus(id);
            if (Result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Status";

            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
