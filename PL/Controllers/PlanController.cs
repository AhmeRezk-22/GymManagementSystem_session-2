using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
            => _planService = planService;

        // GET: /Plan
        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllAsync();
            var vms = plans.Select(p => new PlanViewModel
            {
                Id           = p.Id,
                Name         = p.Name,
                Description  = p.Description,
                DurationDays = p.DurationDays,
                Price        = p.Price,
                IsActive     = p.IsActive
            });
            return View(vms);
        }

        // GET: /Plan/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _planService.GetByIdAsync(id);
            if (plan is null) return NotFound();

            return View(new PlanViewModel
            {
                Id           = plan.Id,
                Name         = plan.Name,
                Description  = plan.Description,
                DurationDays = plan.DurationDays,
                Price        = plan.Price,
                IsActive     = plan.IsActive
            });
        }

        // GET: /Plan/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _planService.GetByIdAsync(id);
            if (plan is null) return NotFound();

            return View(new EditPlanViewModel
            {
                Id           = plan.Id,
                PlanName     = plan.Name,
                Description  = plan.Description,
                DurationDays = plan.DurationDays,
                Price        = plan.Price
            });
        }

        // POST: /Plan/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditPlanViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _planService.UpdateAsync(new UpdatePlanDto
            {
                Id           = vm.Id,
                PlanName     = vm.PlanName,
                Description  = vm.Description,
                DurationDays = vm.DurationDays,
                Price        = vm.Price
            });

            if (!success)
            {
                ModelState.AddModelError("WrongData", error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Plan/Activate/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var (success, error) = await _planService.ToggleActiveAsync(id);

            if (!success)
                TempData["ErrorMessage"] = error;
            else
                TempData["SuccessMessage"] = "Plan status updated.";

            return RedirectToAction(nameof(Index));
        }
    }
}
