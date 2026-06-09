using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.Implementations
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _uow;

        public SessionService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<SessionDto>> GetAllAsync()
        {
            var sessions = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .ToListAsync();
            return sessions.Select(Map);
        }

        public async Task<SessionDto?> GetByIdAsync(int id)
        {
            var session = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .FirstOrDefaultAsync(s => s.Id == id);
            return session is null ? null : Map(session);
        }

        public async Task<IEnumerable<SessionDto>> GetUpcomingAsync()
        {
            var now = DateTime.Now;
            var sessions = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .Where(s => s.StartDate > now)
                .ToListAsync();
            return sessions.Select(Map);
        }

        public async Task<IEnumerable<SessionDto>> GetOngoingAsync()
        {
            var now = DateTime.Now;
            var sessions = await _uow.Sessions.Query()
                .Include(s => s.Trainer)
                .Include(s => s.Category)
                .Include(s => s.Bookings)
                .Where(s => s.StartDate <= now && s.EndDate >= now)
                .ToListAsync();
            return sessions.Select(Map);
        }

        public async Task<(bool Success, string? Error)> CreateAsync(CreateSessionDto dto)
        {
            // Business rule: end date must be after start date
            if (dto.EndDate <= dto.StartDate)
                return (false, "End date must be after start date.");

            var trainerExists = await _uow.Trainers.ExistsAsync(t => t.Id == dto.TrainerId);
            if (!trainerExists) return (false, "Trainer not found.");

            var categoryExists = await _uow.Categories.ExistsAsync(c => c.Id == dto.CategoryId);
            if (!categoryExists) return (false, "Category not found.");

            var session = new Session
            {
                Description = dto.Description,
                Capacity    = dto.Capacity,
                StartDate   = dto.StartDate,
                EndDate     = dto.EndDate,
                TrainerId   = dto.TrainerId,
                CategoryId  = dto.CategoryId
            };

            await _uow.Sessions.AddAsync(session);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(UpdateSessionDto dto)
        {
            var session = await _uow.Sessions.GetByIdAsync(dto.Id);
            if (session is null) return (false, "Session not found.");

            if (dto.EndDate <= dto.StartDate)
                return (false, "End date must be after start date.");

            session.Description = dto.Description;
            session.Capacity    = dto.Capacity;
            session.StartDate   = dto.StartDate;
            session.EndDate     = dto.EndDate;
            session.TrainerId   = dto.TrainerId;

            _uow.Sessions.Update(session);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var session = await _uow.Sessions.GetByIdAsync(id);
            if (session is null) return (false, "Session not found.");

            // Business rule: cannot delete sessions with future dates
            if (session.StartDate > DateTime.Now)
                return (false, "Cannot delete a future session. Cancel it first.");

            _uow.Sessions.Delete(session);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        private static SessionDto Map(Session s) => new()
        {
            Id           = s.Id,
            Description  = s.Description,
            Capacity     = s.Capacity,
            StartDate    = s.StartDate,
            EndDate      = s.EndDate,
            TrainerId    = s.TrainerId,
            TrainerName  = s.Trainer?.Name ?? "",
            CategoryId   = s.CategoryId,
            CategoryName = s.Category?.CategoryName ?? "",
            BookedCount  = s.Bookings?.Count ?? 0
        };
    }
}
