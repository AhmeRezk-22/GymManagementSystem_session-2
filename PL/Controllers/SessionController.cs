using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService  _sessionService;
        private readonly ITrainerService  _trainerService;
        private readonly IUnitOfWork      _uow;

        public SessionController(ISessionService sessionService,
                                 ITrainerService trainerService,
                                 IUnitOfWork uow)
        {
            _sessionService = sessionService;
            _trainerService = trainerService;
            _uow            = uow;
        }

        public async Task<IActionResult> Index()
        {
            var sessions = await _sessionService.GetAllAsync();
            var vms = sessions.Select(s => new SessionListViewModel
            {
                Id           = s.Id,
                Description  = s.Description,
                Capacity     = s.Capacity,
                BookedCount  = s.BookedCount,
                StartDate    = s.StartDate,
                EndDate      = s.EndDate,
                TrainerName  = s.TrainerName,
                CategoryName = s.CategoryName
            });
            return View(vms);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new CreateSessionViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel vm)
        {
            if (!ModelState.IsValid) { await PopulateDropdowns(); return View(vm); }

            var (success, error) = await _sessionService.CreateAsync(new CreateSessionDto
            {
                Description = vm.Description,
                Capacity    = vm.Capacity,
                StartDate   = vm.StartDate,
                EndDate     = vm.EndDate,
                TrainerId   = vm.TrainerId,
                CategoryId  = vm.CategoryId
            });

            if (!success) { ModelState.AddModelError(string.Empty, error!); await PopulateDropdowns(); return View(vm); }

            TempData["SuccessMessage"] = "Session created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var s = await _sessionService.GetByIdAsync(id);
            if (s is null) return NotFound();
            return View(s);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var s = await _sessionService.GetByIdAsync(id);
            if (s is null) return NotFound();
            await PopulateTrainers();
            return View(new EditSessionViewModel
            {
                Id = s.Id, Description = s.Description, Capacity = s.Capacity,
                StartDate = s.StartDate, EndDate = s.EndDate, TrainerId = s.TrainerId
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditSessionViewModel vm)
        {
            if (!ModelState.IsValid) { await PopulateTrainers(); return View(vm); }

            var (success, error) = await _sessionService.UpdateAsync(new UpdateSessionDto
            {
                Id = vm.Id, Description = vm.Description, Capacity = vm.Capacity,
                StartDate = vm.StartDate, EndDate = vm.EndDate, TrainerId = vm.TrainerId
            });

            if (!success) { ModelState.AddModelError(string.Empty, error!); await PopulateTrainers(); return View(vm); }

            TempData["SuccessMessage"] = "Session updated.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var s = await _sessionService.GetByIdAsync(id);
            if (s is null) return NotFound();
            ViewBag.SessionId = id;
            ViewBag.Session   = s;
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _sessionService.DeleteAsync(id);
            if (!success) { TempData["ErrorMessage"] = error; return RedirectToAction(nameof(Delete), new { id }); }
            TempData["SuccessMessage"] = "Session deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            var trainers   = await _trainerService.GetAllAsync();
            var categories = await _uow.Categories.GetAllAsync();
            ViewBag.Trainers   = new SelectList(trainers,   "Id", "Name");
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");
        }

        private async Task PopulateTrainers()
        {
            var trainers = await _trainerService.GetAllAsync();
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
