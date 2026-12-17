using GymManagementSystem.BLL.DTOS.Trainer;
using GymManagementSystem.BLL.Services.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainers(false,ct);
            return View(trainers);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerById(id,ct);
            if(trainer == null) { 
                TempData["ErrorMessage"] = "Trainer is not exist!";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }
        public async Task<IActionResult> Create( CancellationToken ct)
        {
            return View();
        }

            [HttpPost]
        public  async Task<IActionResult> Create(CreateTrainerDto trainerdto,CancellationToken ct)
        {
           var res =await _trainerService.AddTrainer(trainerdto);
            if (res)
            {
                TempData["SucsessMessage"] = "Trainer Added SucsessFully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Failed To Add!";
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id,CancellationToken ct) {
            var trainer =await _trainerService.GetTrainerToUpdatesAsync(id,ct);
                if (trainer == null)
                {
                    TempData["ErrorMessage"] = "Trainer is not exist!";
                    return RedirectToAction("Index");
                }
              
            
            return  View(trainer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id,TrainerUpdateDto updatetrainer, CancellationToken ct)
        {
            var res = await _trainerService.EditTrainer(id, updatetrainer, ct);
            if (res)
            {
                TempData["SucsessMessage"] = "Trainer Updated Sucsessfully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Failed  To Update!";
            }

            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>DeleteConfirmed(int id,CancellationToken ct)
        {
            var deletetrainer = await _trainerService.DeleteTrainer(id, ct);
            if (deletetrainer)
            {
                TempData["SucsessMessage"] = "Trainer Deleted Sucsessfully!";

            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Failed  To Delete";
            }
            return RedirectToAction("Index");

        }
    }
}
