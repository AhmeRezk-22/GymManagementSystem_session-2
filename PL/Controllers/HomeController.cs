using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PL.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IMemberService  _memberService;
        private readonly ITrainerService _trainerService;
        private readonly ISessionService _sessionService;
        private readonly IPlanService    _planService;

        public HomeController(
            IMemberService  memberService,
            ITrainerService trainerService,
            ISessionService sessionService,
            IPlanService    planService)
        {
            _memberService  = memberService;
            _trainerService = trainerService;
            _sessionService = sessionService;
            _planService    = planService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.MembersCount  = (await _memberService.GetAllAsync()).Count();
            ViewBag.TrainersCount = (await _trainerService.GetAllAsync()).Count();
            ViewBag.SessionsCount = (await _sessionService.GetAllAsync()).Count();
            ViewBag.PlansCount    = (await _planService.GetAllAsync()).Count(p => p.IsActive);
            return View();
        }
    }
}
