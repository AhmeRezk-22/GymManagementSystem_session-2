using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class MemberPlanController : Controller
    {
        private readonly IMembershipService _membershipService;
        private readonly IMemberService     _memberService;
        private readonly IPlanService       _planService;

        public MemberPlanController(
            IMembershipService membershipService,
            IMemberService     memberService,
            IPlanService       planService)
        {
            _membershipService = membershipService;
            _memberService     = memberService;
            _planService       = planService;
        }

        // GET: /MemberPlan
        public async Task<IActionResult> Index()
        {
            var memberships = await _membershipService.GetAllAsync();
            var vms = memberships.Select(ms => new MembershipViewModel
            {
                MemberId   = ms.MemberId,
                MemberName = ms.MemberName,
                PlanId     = ms.PlanId,
                PlanName   = ms.PlanName,
                StartDate  = ms.StartDate,
                EndDate    = ms.EndDate,
                Status     = ms.Status
            });
            return View(vms);
        }

        // GET: /MemberPlan/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new CreateMembershipViewModel());
        }

        // POST: /MemberPlan/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(vm);
            }

            var (success, error) = await _membershipService.CreateAsync(new CreateMembershipDto
            {
                MemberId = vm.MemberId,
                PlanId   = vm.PlanId
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await PopulateDropdowns();
                return View(vm);
            }

            TempData["SuccessMessage"] = "Membership assigned successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /MemberPlan/Cancel
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, int planId)
        {
            var (success, error) = await _membershipService.CancelAsync(memberId, planId);

            if (!success)
                TempData["ErrorMessage"] = error;
            else
                TempData["SuccessMessage"] = "Membership cancelled.";

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            var members = await _memberService.GetAllAsync();
            var plans   = (await _planService.GetAllAsync()).Where(p => p.IsActive);

            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.Plans   = new SelectList(plans,   "Id", "Name");
        }
    }
}
