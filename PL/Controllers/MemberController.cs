using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IWebHostEnvironment _env;

        public MemberController(IMemberService memberService, IWebHostEnvironment env)
        {
            _memberService = memberService;
            _env           = env;
        }

        // GET: /Member
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllAsync();
            var vms = members.Select(m => new MemberListViewModel
            {
                Id       = m.Id,
                Name     = m.Name,
                Email    = m.Email,
                Phone    = m.Phone,
                Photo    = m.Photo,
                JoinDate = m.JoinDate
            });
            return View(vms);
        }

        // GET: /Member/Create
        public IActionResult Create() => View(new CreateMemberViewModel());

        // POST: /Member/CreateMember
        [HttpPost, ValidateAntiForgeryToken, ActionName("CreateMember")]
        public async Task<IActionResult> CreateMember(CreateMemberViewModel vm)
        {
            if (!ModelState.IsValid) return View("Create", vm);

            var (success, error) = await _memberService.CreateAsync(new CreateMemberDto
            {
                Name           = vm.Name,
                Email          = vm.Email,
                Phone          = vm.Phone,
                DateOfBirth    = vm.DateOfBirth,
                Gender         = vm.Gender,
                BuildingNumber = vm.BuildingNumber,
                Street         = vm.Street,
                City           = vm.City,
                PhotoFile      = vm.PhotoFile,
                Height         = vm.Height,
                Weight         = vm.Weight,
                BloodType      = vm.BloodType,
                Note           = vm.Note
            }, _env.WebRootPath);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View("Create", vm);
            }

            TempData["SuccessMessage"] = "Member added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Member/MemberDetails/5
        public async Task<IActionResult> MemberDetails(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m is null) return NotFound();

            return View(new MemberDetailsViewModel
            {
                Id             = m.Id,
                Name           = m.Name,
                Email          = m.Email,
                Phone          = m.Phone,
                DateOfBirth    = m.DateOfBirth,
                Gender         = m.Gender.ToString(),
                BuildingNumber = m.BuildingNumber,
                Street         = m.Street,
                City           = m.City,
                Photo          = m.Photo,
                JoinDate       = m.JoinDate
            });
        }

        // GET: /Member/HealthRecordDetails/5
        public async Task<IActionResult> HealthRecordDetails(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m?.HealthRecord is null) return NotFound();

            var hr = m.HealthRecord;
            return View(new HealthRecordViewModel
            {
                Height     = hr.Height,
                Weight     = hr.Weight,
                BloodType  = hr.BloodType.ToString(),
                Note       = hr.Note,
                LastUpdate = hr.LastUpdate
            });
        }

        // GET: /Member/MemberEdit/5
        public async Task<IActionResult> MemberEdit(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m is null) return NotFound();

            return View(new EditMemberViewModel
            {
                Id             = m.Id,
                Email          = m.Email,
                Phone          = m.Phone,
                BuildingNumber = m.BuildingNumber,
                Street         = m.Street,
                City           = m.City
            });
        }

        // POST: /Member/MemberEdit
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MemberEdit(EditMemberViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _memberService.UpdateAsync(new UpdateMemberDto
            {
                Id             = vm.Id,
                Email          = vm.Email,
                Phone          = vm.Phone,
                BuildingNumber = vm.BuildingNumber,
                Street         = vm.Street,
                City           = vm.City
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Member/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m is null) return NotFound();

            ViewBag.MemberName = m.Name;
            ViewBag.MemberId   = id;
            return View();
        }

        // POST: /Member/DeleteConfirmed
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _memberService.DeleteAsync(id);

            if (!success)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
