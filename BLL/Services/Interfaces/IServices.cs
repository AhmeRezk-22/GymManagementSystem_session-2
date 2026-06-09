using BLL.DTOs;

namespace BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanDto>> GetAllAsync();
        Task<PlanDto?> GetByIdAsync(int id);
        Task<(bool Success, string? Error)> UpdateAsync(UpdatePlanDto dto);
        Task<(bool Success, string? Error)> ToggleActiveAsync(int id);
    }

    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllAsync();
        Task<MemberDto?> GetByIdAsync(int id);
        Task<(bool Success, string? Error)> CreateAsync(CreateMemberDto dto, string webRootPath);
        Task<(bool Success, string? Error)> UpdateAsync(UpdateMemberDto dto);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }

    public interface ITrainerService
    {
        Task<IEnumerable<TrainerDto>> GetAllAsync();
        Task<TrainerDto?> GetByIdAsync(int id);
        Task<(bool Success, string? Error)> CreateAsync(CreateTrainerDto dto);
        Task<(bool Success, string? Error)> UpdateAsync(UpdateTrainerDto dto);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }

    public interface ISessionService
    {
        Task<IEnumerable<SessionDto>> GetAllAsync();
        Task<SessionDto?> GetByIdAsync(int id);
        Task<(bool Success, string? Error)> CreateAsync(CreateSessionDto dto);
        Task<(bool Success, string? Error)> UpdateAsync(UpdateSessionDto dto);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
        Task<IEnumerable<SessionDto>> GetUpcomingAsync();
        Task<IEnumerable<SessionDto>> GetOngoingAsync();
    }

    public interface IMembershipService
    {
        Task<IEnumerable<MembershipDto>> GetAllAsync();
        Task<IEnumerable<MembershipDto>> GetByMemberIdAsync(int memberId);
        Task<(bool Success, string? Error)> CreateAsync(CreateMembershipDto dto);
        Task<(bool Success, string? Error)> CancelAsync(int memberId, int planId);
    }

    public interface IBookingService
    {
        Task<IEnumerable<BookingDto>> GetByMemberIdAsync(int memberId);
        Task<IEnumerable<BookingDto>> GetBySessionIdAsync(int sessionId);
        Task<(bool Success, string? Error)> CreateAsync(CreateBookingDto dto);
        Task<(bool Success, string? Error)> CancelAsync(int memberId, int sessionId);
        Task<(bool Success, string? Error)> MarkAttendanceAsync(int memberId, int sessionId);
    }
}
