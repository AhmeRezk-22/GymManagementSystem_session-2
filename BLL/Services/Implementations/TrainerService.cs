using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Entities;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services.Implementations
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _uow;

        public TrainerService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<TrainerDto>> GetAllAsync()
        {
            var trainers = await _uow.Trainers.GetAllAsync();
            return trainers.Select(Map);
        }

        public async Task<TrainerDto?> GetByIdAsync(int id)
        {
            var trainer = await _uow.Trainers.GetByIdAsync(id);
            return trainer is null ? null : Map(trainer);
        }

        public async Task<(bool Success, string? Error)> CreateAsync(CreateTrainerDto dto)
        {
            if (await _uow.Trainers.ExistsAsync(t => t.Email == dto.Email))
                return (false, "Email already exists.");
            if (await _uow.Trainers.ExistsAsync(t => t.Phone == dto.Phone))
                return (false, "Phone already exists.");

            var trainer = new Trainer
            {
                Name           = dto.Name,
                Email          = dto.Email,
                Phone          = dto.Phone,
                DateOfBirth    = dto.DateOfBirth,
                Gender         = dto.Gender,
                BuildingNumber = dto.BuildingNumber,
                Street         = dto.Street,
                City           = dto.City,
                Specialties    = dto.Specialties
                // HireDate set by DB default
            };

            await _uow.Trainers.AddAsync(trainer);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(UpdateTrainerDto dto)
        {
            var trainer = await _uow.Trainers.GetByIdAsync(dto.Id);
            if (trainer is null) return (false, "Trainer not found.");

            if (await _uow.Trainers.ExistsAsync(t => t.Email == dto.Email && t.Id != dto.Id))
                return (false, "Email already in use.");
            if (await _uow.Trainers.ExistsAsync(t => t.Phone == dto.Phone && t.Id != dto.Id))
                return (false, "Phone already in use.");

            trainer.Email          = dto.Email;
            trainer.Phone          = dto.Phone;
            trainer.BuildingNumber = dto.BuildingNumber;
            trainer.Street         = dto.Street;
            trainer.City           = dto.City;
            trainer.Specialties    = dto.Specialties;

            _uow.Trainers.Update(trainer);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var trainer = await _uow.Trainers.GetByIdAsync(id);
            if (trainer is null) return (false, "Trainer not found.");

            // Business rule: cannot delete trainer with future sessions
            var hasFutureSessions = await _uow.Sessions.ExistsAsync(
                s => s.TrainerId == id && s.StartDate > DateTime.Now);
            if (hasFutureSessions)
                return (false, "Cannot delete a trainer who has upcoming sessions.");

            _uow.Trainers.Delete(trainer);
            await _uow.SaveChangesAsync();
            return (true, null);
        }

        private static TrainerDto Map(Trainer t) => new()
        {
            Id             = t.Id,
            Name           = t.Name,
            Email          = t.Email,
            Phone          = t.Phone,
            DateOfBirth    = t.DateOfBirth,
            Gender         = t.Gender,
            BuildingNumber = t.BuildingNumber,
            Street         = t.Street,
            City           = t.City,
            Specialties    = t.Specialties,
            HireDate       = t.HireDate
        };
    }
}
