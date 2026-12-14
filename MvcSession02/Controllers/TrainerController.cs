using GymManagmentSystemG01.Services.Interfaces;
using GymManagmentSystemG01.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymManagmentSystemG01.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await _trainerService.GetAllTrainerAsync(ct));

        #region Create

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel Model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(Model);

            var result = await _trainerService.CreateTrainerAsync(Model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Can Not Create Trainer");
                return View(Model);
            }

            TempData["SuccessMessage"] = "Trainer Created successfully.";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _trainerService.UpdateTrainerDetailsAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "This Trainer Can Not Be Updated");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer Update successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }

        #endregion 
         
        #region Delete

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _trainerService.RemoveTrainerAsync(id, ct);
            if (result)
                 TempData["SuccessMessage"] = "Trainer deleted successfully.";
            else 
                TempData["ErrorMessage"] = "Trainer can not be deleted.";
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
