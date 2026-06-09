using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class MemberSessionController : Controller
    {
        private readonly IBookingService  _bookingService;
        private readonly ISessionService  _sessionService;
        private readonly IMemberService   _memberService;

        public MemberSessionController(
            IBookingService  bookingService,
            ISessionService  sessionService,
            IMemberService   memberService)
        {
            _bookingService = bookingService;
            _sessionService = sessionService;
            _memberService  = memberService;
        }

        // GET: /MemberSession  — Ongoing + Upcoming sessions
        public async Task<IActionResult> Index()
        {
            var upcoming = await _sessionService.GetUpcomingAsync();
            var ongoing  = await _sessionService.GetOngoingAsync();

            ViewBag.Upcoming = upcoming.Select(s => new SessionListViewModel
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

            ViewBag.Ongoing = ongoing.Select(s => new SessionListViewModel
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

            return View();
        }

        // GET: /MemberSession/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new CreateBookingViewModel());
        }

        // POST: /MemberSession/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(vm);
            }

            var (success, error) = await _bookingService.CreateAsync(new CreateBookingDto
            {
                MemberId  = vm.MemberId,
                SessionId = vm.SessionId
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await PopulateDropdowns();
                return View(vm);
            }

            TempData["SuccessMessage"] = "Session booked successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /MemberSession/GetMembersForUpcomingSession/5
        public async Task<IActionResult> GetMembersForUpcomingSession(int sessionId)
        {
            var bookings = await _bookingService.GetBySessionIdAsync(sessionId);
            ViewBag.SessionId = sessionId;
            var vms = bookings.Select(b => new BookingViewModel
            {
                MemberId    = b.MemberId,
                MemberName  = b.MemberName,
                SessionId   = b.SessionId,
                SessionDesc = b.SessionDesc,
                BookingDate = b.BookingDate,
                IsAttended  = b.IsAttended
            });
            return View(vms);
        }

        // GET: /MemberSession/GetMembersForOngoingSessions/5
        public async Task<IActionResult> GetMembersForOngoingSessions(int sessionId)
        {
            var bookings = await _bookingService.GetBySessionIdAsync(sessionId);
            ViewBag.SessionId = sessionId;
            var vms = bookings.Select(b => new BookingViewModel
            {
                MemberId    = b.MemberId,
                MemberName  = b.MemberName,
                SessionId   = b.SessionId,
                SessionDesc = b.SessionDesc,
                BookingDate = b.BookingDate,
                IsAttended  = b.IsAttended
            });
            return View(vms);
        }

        // POST: /MemberSession/Cancel
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, int sessionId)
        {
            var (success, error) = await _bookingService.CancelAsync(memberId, sessionId);

            if (!success)
                TempData["ErrorMessage"] = error;
            else
                TempData["SuccessMessage"] = "Booking cancelled.";

            return RedirectToAction(nameof(Index));
        }

        // POST: /MemberSession/MarkAttendance
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAttendance(int memberId, int sessionId)
        {
            var (success, error) = await _bookingService.MarkAttendanceAsync(memberId, sessionId);

            if (!success)
                TempData["ErrorMessage"] = error;
            else
                TempData["SuccessMessage"] = "Attendance marked.";

            return RedirectToAction(nameof(GetMembersForOngoingSessions), new { sessionId });
        }

        private async Task PopulateDropdowns()
        {
            var members  = await _memberService.GetAllAsync();
            var sessions = await _sessionService.GetUpcomingAsync();

            ViewBag.Members  = new SelectList(members,  "Id", "Name");
            ViewBag.Sessions = new SelectList(sessions, "Id", "Description");
        }
    }
}
