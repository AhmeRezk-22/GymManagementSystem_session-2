using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.Implementations
{
    // ── MembershipService ─────────────────────────────────────────────────────
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _uow;

        public MembershipService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<MembershipDto>> GetAllAsync()
        {
            var memberships = await _uow.Memberships.Query()
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .ToListAsync();
            return memberships.Select(Map);
        }

        public async Task<IEnumerable<MembershipDto>> GetByMemberIdAsync(int memberId)
        {
            var memberships = await _uow.Memberships.Query()
                .Include(ms => ms.Member)
                .Include(ms => ms.Plan)
                .Where(ms => ms.MemberId == memberId)
                .ToListAsync();
            return memberships.Select(Map);
        }

        public async Task<(bool Success, string? Error)> CreateAsync(CreateMembershipDto dto)
        {
            // BR1: member must exist
            var member = await _uow.Members.GetByIdAsync(dto.MemberId);
            if (member is null) return (false, "Member not found.");

            // BR2: plan must exist
            var plan = await _uow.Plans.GetByIdAsync(dto.PlanId);
            if (plan is null) return (false, "Plan not found.");

            // BR4: only active plans can be assigned
            if (!plan.IsActive) return (false, "This plan is not active.");

            // BR3: member cannot have more than one active membership
            var hasActive = await _uow.Memberships.ExistsAsync(
                ms => ms.MemberId == dto.MemberId && ms.EndDate > DateTime.Now);
            if (hasActive)
                return (false, "Member already has an active membership.");

            var membership = new Membership
            {
                MemberId  = dto.MemberId,
                PlanId    = dto.PlanId,
                StartDate = DateTime.Now,
                // BR5: EndDate auto-calculated
                EndDate   = DateTime.Now.AddDays(plan.DurationDays)
            };

            await _uow.Memberships.AddAsync(membership);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> CancelAsync(int memberId, int planId)
        {
            var membership = await _uow.Memberships.Query()
                .FirstOrDefaultAsync(ms => ms.MemberId == memberId && ms.PlanId == planId);

            if (membership is null) return (false, "Membership not found.");

            // BR8: can only cancel active memberships
            if (membership.EndDate <= DateTime.Now)
                return (false, "Cannot cancel an expired membership.");

            _uow.Memberships.Delete(membership);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        private static MembershipDto Map(Membership ms) => new()
        {
            MemberId   = ms.MemberId,
            MemberName = ms.Member?.Name ?? "",
            PlanId     = ms.PlanId,
            PlanName   = ms.Plan?.Name ?? "",
            StartDate  = ms.StartDate,
            EndDate    = ms.EndDate,
            Status     = ms.Status
        };
    }

    // ── BookingService ────────────────────────────────────────────────────────
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _uow;

        public BookingService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<BookingDto>> GetByMemberIdAsync(int memberId)
        {
            var bookings = await _uow.Bookings.Query()
                .Include(b => b.Session)
                .Where(b => b.MemberId == memberId)
                .ToListAsync();
            return bookings.Select(Map);
        }

        public async Task<IEnumerable<BookingDto>> GetBySessionIdAsync(int sessionId)
        {
            var bookings = await _uow.Bookings.Query()
                .Include(b => b.Member)
                .Where(b => b.SessionId == sessionId)
                .ToListAsync();
            return bookings.Select(Map);
        }

        public async Task<(bool Success, string? Error)> CreateAsync(CreateBookingDto dto)
        {
            var now = DateTime.Now;

            // BR1: member must have an active membership
            var hasActiveMembership = await _uow.Memberships.ExistsAsync(
                ms => ms.MemberId == dto.MemberId && ms.EndDate > now);
            if (!hasActiveMembership)
                return (false, "Member does not have an active membership.");

            // Fetch session
            var session = await _uow.Sessions.Query()
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == dto.SessionId);
            if (session is null) return (false, "Session not found.");

            // BR4: only future sessions can be booked
            if (session.StartDate <= now)
                return (false, "Can only book future sessions.");

            // BR2: session must have available capacity
            if (session.Bookings.Count >= session.Capacity)
                return (false, "Session is fully booked.");

            // BR3: member cannot book the same session twice
            var alreadyBooked = await _uow.Bookings.ExistsAsync(
                b => b.MemberId == dto.MemberId && b.SessionId == dto.SessionId);
            if (alreadyBooked)
                return (false, "Member already booked this session.");

            var booking = new Booking
            {
                MemberId    = dto.MemberId,
                SessionId   = dto.SessionId,
                BookingDate = now,
                IsAttended  = false
            };

            await _uow.Bookings.AddAsync(booking);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> CancelAsync(int memberId, int sessionId)
        {
            var booking = await _uow.Bookings.Query()
                .Include(b => b.Session)
                .FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId);

            if (booking is null) return (false, "Booking not found.");

            // BR5: can only cancel future bookings
            if (booking.Session.StartDate <= DateTime.Now)
                return (false, "Cannot cancel a session that has already started.");

            _uow.Bookings.Delete(booking);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> MarkAttendanceAsync(int memberId, int sessionId)
        {
            var booking = await _uow.Bookings.Query()
                .Include(b => b.Session)
                .FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId);

            if (booking is null) return (false, "Booking not found.");

            var now = DateTime.Now;
            // BR6: attendance only for ongoing sessions
            if (booking.Session.StartDate > now || booking.Session.EndDate < now)
                return (false, "Attendance can only be marked for ongoing sessions.");

            booking.IsAttended = true;
            _uow.Bookings.Update(booking);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        private static BookingDto Map(Booking b) => new()
        {
            MemberId    = b.MemberId,
            MemberName  = b.Member?.Name ?? "",
            SessionId   = b.SessionId,
            SessionDesc = b.Session?.Description ?? "",
            BookingDate = b.BookingDate,
            IsAttended  = b.IsAttended
        };
    }
}
