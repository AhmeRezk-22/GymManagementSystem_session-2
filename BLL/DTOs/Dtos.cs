using DAL.Enums;
using Microsoft.AspNetCore.Http;

namespace BLL.DTOs
{
    // ── Plan ──────────────────────────────────────────────────────────────────
    public class PlanDto
    {
        public int     Id           { get; set; }
        public string  Name         { get; set; } = null!;
        public string  Description  { get; set; } = null!;
        public int     DurationDays { get; set; }
        public decimal Price        { get; set; }
        public bool    IsActive     { get; set; }
    }

    public class UpdatePlanDto
    {
        public int     Id           { get; set; }
        public string  PlanName     { get; set; } = null!;
        public string  Description  { get; set; } = null!;
        public int     DurationDays { get; set; }
        public decimal Price        { get; set; }
    }

    // ── Member ────────────────────────────────────────────────────────────────
    public class MemberDto
    {
        public int      Id             { get; set; }
        public string   Name           { get; set; } = null!;
        public string   Email          { get; set; } = null!;
        public string   Phone          { get; set; } = null!;
        public DateTime DateOfBirth    { get; set; }
        public Gender   Gender         { get; set; }
        public string   BuildingNumber { get; set; } = null!;
        public string   Street         { get; set; } = null!;
        public string   City           { get; set; } = null!;
        public string?  Photo          { get; set; }
        public DateTime JoinDate       { get; set; }
        public HealthRecordDto? HealthRecord { get; set; }
    }

    public class CreateMemberDto
    {
        public string    Name           { get; set; } = null!;
        public string    Email          { get; set; } = null!;
        public string    Phone          { get; set; } = null!;
        public DateTime  DateOfBirth    { get; set; }
        public Gender    Gender         { get; set; }
        public string    BuildingNumber { get; set; } = null!;
        public string    Street         { get; set; } = null!;
        public string    City           { get; set; } = null!;
        public IFormFile? PhotoFile     { get; set; }
        public double    Height         { get; set; }
        public double    Weight         { get; set; }
        public BloodType BloodType      { get; set; }
        public string?   Note           { get; set; }
    }

    public class UpdateMemberDto
    {
        public int    Id             { get; set; }
        public string Email          { get; set; } = null!;
        public string Phone          { get; set; } = null!;
        public string BuildingNumber { get; set; } = null!;
        public string Street         { get; set; } = null!;
        public string City           { get; set; } = null!;
    }

    // ── HealthRecord ──────────────────────────────────────────────────────────
    public class HealthRecordDto
    {
        public double    Height     { get; set; }
        public double    Weight     { get; set; }
        public BloodType BloodType  { get; set; }
        public string?   Note       { get; set; }
        public DateTime  LastUpdate { get; set; }
    }

    // ── Trainer ───────────────────────────────────────────────────────────────
    public class TrainerDto
    {
        public int         Id             { get; set; }
        public string      Name           { get; set; } = null!;
        public string      Email          { get; set; } = null!;
        public string      Phone          { get; set; } = null!;
        public DateTime    DateOfBirth    { get; set; }
        public Gender      Gender         { get; set; }
        public string      BuildingNumber { get; set; } = null!;
        public string      Street         { get; set; } = null!;
        public string      City           { get; set; } = null!;
        public Specialties Specialties    { get; set; }
        public DateTime    HireDate       { get; set; }
    }

    public class CreateTrainerDto
    {
        public string      Name           { get; set; } = null!;
        public string      Email          { get; set; } = null!;
        public string      Phone          { get; set; } = null!;
        public DateTime    DateOfBirth    { get; set; }
        public Gender      Gender         { get; set; }
        public string      BuildingNumber { get; set; } = null!;
        public string      Street         { get; set; } = null!;
        public string      City           { get; set; } = null!;
        public Specialties Specialties    { get; set; }
    }

    public class UpdateTrainerDto
    {
        public int         Id             { get; set; }
        public string      Email          { get; set; } = null!;
        public string      Phone          { get; set; } = null!;
        public string      BuildingNumber { get; set; } = null!;
        public string      Street         { get; set; } = null!;
        public string      City           { get; set; } = null!;
        public Specialties Specialties    { get; set; }
    }

    // ── Session ───────────────────────────────────────────────────────────────
    public class SessionDto
    {
        public int      Id           { get; set; }
        public string   Description  { get; set; } = null!;
        public int      Capacity     { get; set; }
        public DateTime StartDate    { get; set; }
        public DateTime EndDate      { get; set; }
        public int      TrainerId    { get; set; }
        public string   TrainerName  { get; set; } = null!;
        public int      CategoryId   { get; set; }
        public string   CategoryName { get; set; } = null!;
        public int      BookedCount  { get; set; }
    }

    public class CreateSessionDto
    {
        public string   Description { get; set; } = null!;
        public int      Capacity    { get; set; }
        public DateTime StartDate   { get; set; }
        public DateTime EndDate     { get; set; }
        public int      TrainerId   { get; set; }
        public int      CategoryId  { get; set; }
    }

    public class UpdateSessionDto
    {
        public int      Id          { get; set; }
        public string   Description { get; set; } = null!;
        public int      Capacity    { get; set; }
        public DateTime StartDate   { get; set; }
        public DateTime EndDate     { get; set; }
        public int      TrainerId   { get; set; }
    }

    // ── Membership ────────────────────────────────────────────────────────────
    public class MembershipDto
    {
        public int      MemberId   { get; set; }
        public string   MemberName { get; set; } = null!;
        public int      PlanId     { get; set; }
        public string   PlanName   { get; set; } = null!;
        public DateTime StartDate  { get; set; }
        public DateTime EndDate    { get; set; }
        public string   Status     { get; set; } = null!;
    }

    public class CreateMembershipDto
    {
        public int MemberId { get; set; }
        public int PlanId   { get; set; }
    }

    // ── Booking ───────────────────────────────────────────────────────────────
    public class BookingDto
    {
        public int      MemberId    { get; set; }
        public string   MemberName  { get; set; } = null!;
        public int      SessionId   { get; set; }
        public string   SessionDesc { get; set; } = null!;
        public DateTime BookingDate { get; set; }
        public bool     IsAttended  { get; set; }
    }

    public class CreateBookingDto
    {
        public int MemberId  { get; set; }
        public int SessionId { get; set; }
    }

    // ── Account ───────────────────────────────────────────────────────────────
    public class LoginDto
    {
        public string Email      { get; set; } = null!;
        public string Password   { get; set; } = null!;
        public bool   RememberMe { get; set; }
    }
}
