using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly IUnitOfWork _uow;

        public MemberService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<MemberDto>> GetAllAsync()
        {
            var members = await _uow.Members.Query()
                .Include(m => m.HealthRecord)
                .ToListAsync();
            return members.Select(Map);
        }

        public async Task<MemberDto?> GetByIdAsync(int id)
        {
            var member = await _uow.Members.Query()
                .Include(m => m.HealthRecord)
                .FirstOrDefaultAsync(m => m.Id == id);
            return member is null ? null : Map(member);
        }

        public async Task<(bool Success, string? Error)> CreateAsync(CreateMemberDto dto, string webRootPath)
        {
            // Business rules
            if (await _uow.Members.ExistsAsync(m => m.Email == dto.Email))
                return (false, "Email already exists.");
            if (await _uow.Members.ExistsAsync(m => m.Phone == dto.Phone))
                return (false, "Phone already exists.");

            string? photoPath = null;
            if (dto.PhotoFile is not null && dto.PhotoFile.Length > 0)
            {
                var uploads = Path.Combine(webRootPath, "uploads", "members");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(dto.PhotoFile.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await dto.PhotoFile.CopyToAsync(stream);
                photoPath = $"/uploads/members/{fileName}";
            }

            var member = new Member
            {
                Name           = dto.Name,
                Email          = dto.Email,
                Phone          = dto.Phone,
                DateOfBirth    = dto.DateOfBirth,
                Gender         = dto.Gender,
                BuildingNumber = dto.BuildingNumber,
                Street         = dto.Street,
                City           = dto.City,
                Photo          = photoPath,
                // JoinDate set by DB default
                HealthRecord   = new HealthRecord
                {
                    Height     = dto.Height,
                    Weight     = dto.Weight,
                    BloodType  = dto.BloodType,
                    Note       = dto.Note,
                    LastUpdate = DateTime.Now
                }
            };

            await _uow.Members.AddAsync(member);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(UpdateMemberDto dto)
        {
            var member = await _uow.Members.GetByIdAsync(dto.Id);
            if (member is null) return (false, "Member not found.");

            if (await _uow.Members.ExistsAsync(m => m.Email == dto.Email && m.Id != dto.Id))
                return (false, "Email already in use.");
            if (await _uow.Members.ExistsAsync(m => m.Phone == dto.Phone && m.Id != dto.Id))
                return (false, "Phone already in use.");

            member.Email          = dto.Email;
            member.Phone          = dto.Phone;
            member.BuildingNumber = dto.BuildingNumber;
            member.Street         = dto.Street;
            member.City           = dto.City;

            _uow.Members.Update(member);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var member = await _uow.Members.GetByIdAsync(id);
            if (member is null) return (false, "Member not found.");

            // Business rule: cannot delete member with active bookings
            var futureBookings = await _uow.Bookings.Query()
                .Include(b => b.Session)
                .Where(b => b.MemberId == id && b.Session.StartDate > DateTime.Now)
                .AnyAsync();
            var hasActiveBooking = futureBookings;
            if (hasActiveBooking)
                return (false, "Cannot delete a member with active bookings.");

            _uow.Members.Delete(member);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        private static MemberDto Map(Member m) => new()
        {
            Id             = m.Id,
            Name           = m.Name,
            Email          = m.Email,
            Phone          = m.Phone,
            DateOfBirth    = m.DateOfBirth,
            Gender         = m.Gender,
            BuildingNumber = m.BuildingNumber,
            Street         = m.Street,
            City           = m.City,
            Photo          = m.Photo,
            JoinDate       = m.JoinDate,
            HealthRecord   = m.HealthRecord is null ? null : new HealthRecordDto
            {
                Height     = m.HealthRecord.Height,
                Weight     = m.HealthRecord.Weight,
                BloodType  = m.HealthRecord.BloodType,
                Note       = m.HealthRecord.Note,
                LastUpdate = m.HealthRecord.LastUpdate
            }
        };
    }
}
