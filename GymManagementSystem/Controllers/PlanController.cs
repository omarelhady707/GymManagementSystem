using GymManagementSystem.BLL.DTOS.Plan;
using GymManagementSystem.BLL.Services.interfaces;
using GymManagementSystem.DAL.Repositories.Classes;
using GymManagementSystem.DAL.Repositories.Interfaces;
using GymManagementSystem.Dbcontexts;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles ="SuperAdmin")]

    public class PlanController : Controller
    {
        // baseurl/Plan/index
        private readonly IPlanService _planservice;
        public PlanController(IPlanService planservice)
        {
            _planservice = planservice;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planservice.GetAllPlansAsync();
            return View(plans);
        }
        public async Task<IActionResult> Create(CancellationToken ct)
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(PlanDto plan, CancellationToken ct)
        {
            var res = await _planservice.ADDPlanAsync(plan, ct);
            if (res)
            {
                TempData["SucsessMessage"] = "Plan Added SucssessFully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Plan Failed To Add!";

            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await _planservice.GetplanById(id, ct);
            return View(plan);
        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planservice.GetplanById(id, ct);
            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,UpdatePlanDto plan, CancellationToken ct)
        {
            var res = await _planservice.UpdatePlanAsync(id, plan, ct);
            if (res)
            {
                TempData["SucsessMessage"] = "Plan Updated SucssessFully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Plan Failed To Update!";

            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var res= await _planservice.ActivateorDeActivatePlanAsync(id, false,ct);
            if (res)
            {
                TempData["SucsessMessage"] = "Plan Status Changed!";

            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status Failed To Change!";
            }
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
        {
            var res = await _planservice.ActivateorDeActivatePlanAsync(id, true, ct);
            if (res)
            {
                TempData["SucsessMessage"] = "Plan Status Changed!";

            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status Failed To Change!";
            }
            return RedirectToAction("Index");
        }

    }
}