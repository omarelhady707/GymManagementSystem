using GymManagementSystem.BLL.DTOS.Session;
using GymManagementSystem.BLL.Services.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]

    public class SessionController : Controller
    {
        public ISesssionService _sessoinService { get; set; }

        public SessionController(ISesssionService sessoinService)
        {
            _sessoinService = sessoinService;
        }


        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var sessions = await _sessoinService.GetAllSessionsAsync(false, ct);
            return View(sessions);
        }
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await GetTraniers_Categories_DropList(ct);
            return View();


        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionDto session, CancellationToken ct = default)
        {

            var newsession = await _sessoinService.AddSessionAysnc(session, ct);
            if (newsession)
            {
                TempData["SuccessMessage"] = "Session Added SucssessFully!";
                return RedirectToAction("Index");

            }
            else
            {
                TempData["ErrorMessage"] = "Session Failed To Create!";

            }
            await GetTraniers_Categories_DropList(ct);
            return View();

        }
        private async Task GetTraniers_Categories_DropList(CancellationToken ct = default)
        {
            var trainers = await _sessoinService.GetTrainerDropDownList(ct: ct);
            var categories = await _sessoinService.GetCategoryDropDownList(ct: ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");
        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessoinService.GetSessionToUpdateAsync(id, ct);
            var trainers = await _sessoinService.GetTrainerDropDownList(ct: ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
            return View(session);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditSessionDto sessionupdated, CancellationToken ct)
        {
            var res = await _sessoinService.UpdateSessionAsync(id, sessionupdated, ct);
            if (res)
            {
                TempData["SuccessMessage"] = "Session Updated SucssessFully!";
                return RedirectToAction("Index");

            }
            else
            {
                TempData["ErrorMessage"] = "Session Failed To Updated!";

            }
            var trainers = await _sessoinService.GetTrainerDropDownList(ct: ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");

            return View();
        }
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return View();
        }
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var res = await _sessoinService.DeleteSession(id, ct);
            if (res)
            {
                TempData["SuccessMessage"] = "Session Deleted SucssessFully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Session Failed To Delete!";

            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessoinService.GetSessionByIdAsync(id,ct);
            if(session==null)
                return NotFound();
            return View(session);
        }
    }
}
