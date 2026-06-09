using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
            => _trainerService = trainerService;

        // GET: /Trainer
        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerService.GetAllAsync();
            var vms = trainers.Select(t => new TrainerListViewModel
            {
                Id          = t.Id,
                Name        = t.Name,
                Email       = t.Email,
                Phone       = t.Phone,
                Specialties = t.Specialties.ToString(),
                HireDate    = t.HireDate
            });
            return View(vms);
        }

        // GET: /Trainer/Create
        public IActionResult Create() => View(new CreateTrainerViewModel());

        // POST: /Trainer/CreateTrainer
        [HttpPost, ValidateAntiForgeryToken, ActionName("CreateTrainer")]
        public async Task<IActionResult> CreateTrainer(CreateTrainerViewModel vm)
        {
            if (!ModelState.IsValid) return View("Create", vm);

            var (success, error) = await _trainerService.CreateAsync(new CreateTrainerDto
            {
                Name           = vm.Name,
                Email          = vm.Email,
                Phone          = vm.Phone,
                DateOfBirth    = vm.DateOfBirth,
                Gender         = vm.Gender,
                BuildingNumber = vm.BuildingNumber,
                Street         = vm.Street,
                City           = vm.City,
                Specialties    = vm.Specialties
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View("Create", vm);
            }

            TempData["SuccessMessage"] = "Trainer added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Trainer/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var t = await _trainerService.GetByIdAsync(id);
            if (t is null) return NotFound();

            ViewBag.Trainer = t;
            return View(t);
        }

        // GET: /Trainer/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var t = await _trainerService.GetByIdAsync(id);
            if (t is null) return NotFound();

            return View(new EditTrainerViewModel
            {
                Id             = t.Id,
                Email          = t.Email,
                Phone          = t.Phone,
                BuildingNumber = t.BuildingNumber,
                Street         = t.Street,
                City           = t.City,
                Specialties    = t.Specialties
            });
        }

        // POST: /Trainer/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditTrainerViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _trainerService.UpdateAsync(new UpdateTrainerDto
            {
                Id             = vm.Id,
                Email          = vm.Email,
                Phone          = vm.Phone,
                BuildingNumber = vm.BuildingNumber,
                Street         = vm.Street,
                City           = vm.City,
                Specialties    = vm.Specialties
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Trainer/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _trainerService.GetByIdAsync(id);
            if (t is null) return NotFound();

            ViewBag.TrainerName = t.Name;
            ViewBag.TrainerId   = id;
            return View();
        }

        // POST: /Trainer/DeleteConfirmed
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _trainerService.DeleteAsync(id);

            if (!success)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
