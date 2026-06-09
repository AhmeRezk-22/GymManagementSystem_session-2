using DAL.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PL.ViewModels
{
    // ── Plan ViewModels ───────────────────────────────────────────────────────
    public class PlanViewModel
    {
        public int     Id           { get; set; }
        public string  Name         { get; set; } = null!;
        public string  Description  { get; set; } = null!;
        public int     DurationDays { get; set; }
        public decimal Price        { get; set; }
        public bool    IsActive     { get; set; }
    }

    public class EditPlanViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Plan Name")]
        public string PlanName { get; set; } = null!;

        [Required, Range(1, 365)]
        public int DurationDays { get; set; }

        [Required, Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required, MaxLength(200)]
        public string Description { get; set; } = null!;
    }

    // ── Member ViewModels ─────────────────────────────────────────────────────
    public class MemberListViewModel
    {
        public int    Id       { get; set; }
        public string Name     { get; set; } = null!;
        public string Email    { get; set; } = null!;
        public string Phone    { get; set; } = null!;
        public string? Photo   { get; set; }
        public DateTime JoinDate { get; set; }
    }

    public class MemberDetailsViewModel
    {
        public int    Id             { get; set; }
        public string Name           { get; set; } = null!;
        public string Email          { get; set; } = null!;
        public string Phone          { get; set; } = null!;
        public DateTime DateOfBirth  { get; set; }
        public string Gender         { get; set; } = null!;
        public string BuildingNumber { get; set; } = null!;
        public string Street         { get; set; } = null!;
        public string City           { get; set; } = null!;
        public string? Photo         { get; set; }
        public DateTime JoinDate     { get; set; }
        public HealthRecordViewModel? HealthRecord { get; set; }
    }

    public class CreateMemberViewModel
    {
        [Required] public string Name           { get; set; } = null!;
        [Required, EmailAddress] public string Email { get; set; } = null!;
        [Required, RegularExpression(@"^(010|011|012|015)\d{8}$",
            ErrorMessage = "Invalid Egyptian phone number.")]
        public string Phone { get; set; } = null!;
        [Required] public DateTime DateOfBirth  { get; set; }
        [Required] public Gender Gender         { get; set; }
        [Required] public string BuildingNumber { get; set; } = null!;
        [Required] public string Street         { get; set; } = null!;
        [Required] public string City           { get; set; } = null!;
        public IFormFile? PhotoFile { get; set; }

        // Health record
        [Required, Range(50, 300)] public double Height { get; set; }
        [Required, Range(20, 500)] public double Weight { get; set; }
        [Required] public BloodType BloodType { get; set; }
        public string? Note { get; set; }
    }

    public class EditMemberViewModel
    {
        public int    Id             { get; set; }
        [Required, EmailAddress] public string Email { get; set; } = null!;
        [Required, RegularExpression(@"^(010|011|012|015)\d{8}$",
            ErrorMessage = "Invalid Egyptian phone number.")]
        public string Phone { get; set; } = null!;
        [Required] public string BuildingNumber { get; set; } = null!;
        [Required] public string Street         { get; set; } = null!;
        [Required] public string City           { get; set; } = null!;
    }

    public class HealthRecordViewModel
    {
        public double Height    { get; set; }
        public double Weight    { get; set; }
        public string BloodType { get; set; } = null!;
        public string? Note     { get; set; }
        public DateTime LastUpdate { get; set; }
    }

    // ── Trainer ViewModels ────────────────────────────────────────────────────
    public class TrainerListViewModel
    {
        public int    Id          { get; set; }
        public string Name        { get; set; } = null!;
        public string Email       { get; set; } = null!;
        public string Phone       { get; set; } = null!;
        public string Specialties { get; set; } = null!;
        public DateTime HireDate  { get; set; }
    }

    public class CreateTrainerViewModel
    {
        [Required] public string Name           { get; set; } = null!;
        [Required, EmailAddress] public string Email { get; set; } = null!;
        [Required, RegularExpression(@"^(010|011|012|015)\d{8}$",
            ErrorMessage = "Invalid Egyptian phone number.")]
        public string Phone { get; set; } = null!;
        [Required] public DateTime DateOfBirth  { get; set; }
        [Required] public Gender Gender         { get; set; }
        [Required] public string BuildingNumber { get; set; } = null!;
        [Required] public string Street         { get; set; } = null!;
        [Required] public string City           { get; set; } = null!;
        [Required] public Specialties Specialties { get; set; }
    }

    public class EditTrainerViewModel
    {
        public int Id { get; set; }
        [Required, EmailAddress] public string Email { get; set; } = null!;
        [Required, RegularExpression(@"^(010|011|012|015)\d{8}$",
            ErrorMessage = "Invalid Egyptian phone number.")]
        public string Phone { get; set; } = null!;
        [Required] public string BuildingNumber { get; set; } = null!;
        [Required] public string Street         { get; set; } = null!;
        [Required] public string City           { get; set; } = null!;
        [Required] public Specialties Specialties { get; set; }
    }

    // ── Session ViewModels ────────────────────────────────────────────────────
    public class SessionListViewModel
    {
        public int    Id           { get; set; }
        public string Description  { get; set; } = null!;
        public int    Capacity     { get; set; }
        public int    BookedCount  { get; set; }
        public DateTime StartDate  { get; set; }
        public DateTime EndDate    { get; set; }
        public string TrainerName  { get; set; } = null!;
        public string CategoryName { get; set; } = null!;
    }

    public class CreateSessionViewModel
    {
        [Required] public string Description { get; set; } = null!;
        [Required, Range(1, 25)] public int Capacity { get; set; }
        [Required] public DateTime StartDate { get; set; }
        [Required] public DateTime EndDate   { get; set; }
        [Required] public int TrainerId      { get; set; }
        [Required] public int CategoryId     { get; set; }
    }

    public class EditSessionViewModel
    {
        public int Id { get; set; }
        [Required] public string Description { get; set; } = null!;
        [Required, Range(1, 25)] public int Capacity { get; set; }
        [Required] public DateTime StartDate { get; set; }
        [Required] public DateTime EndDate   { get; set; }
        [Required] public int TrainerId      { get; set; }
    }

    // ── Membership ViewModels ─────────────────────────────────────────────────
    public class MembershipViewModel
    {
        public int    MemberId   { get; set; }
        public string MemberName { get; set; } = null!;
        public int    PlanId     { get; set; }
        public string PlanName   { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate   { get; set; }
        public string Status      { get; set; } = null!;
    }

    public class CreateMembershipViewModel
    {
        [Required] public int MemberId { get; set; }
        [Required] public int PlanId   { get; set; }
    }

    // ── Booking ViewModels ────────────────────────────────────────────────────
    public class BookingViewModel
    {
        public int    MemberId    { get; set; }
        public string MemberName  { get; set; } = null!;
        public int    SessionId   { get; set; }
        public string SessionDesc { get; set; } = null!;
        public DateTime BookingDate { get; set; }
        public bool   IsAttended  { get; set; }
    }

    public class CreateBookingViewModel
    {
        [Required] public int MemberId  { get; set; }
        [Required] public int SessionId { get; set; }
    }

    // ── Account ViewModels ────────────────────────────────────────────────────
    public class LoginViewModel
    {
        [Required, EmailAddress] public string Email    { get; set; } = null!;
        [Required, DataType(DataType.Password)] public string Password { get; set; } = null!;
        public bool RememberMe { get; set; }
    }
}
