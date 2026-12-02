using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.PL.Models;

public class MemberViewModel
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = "";
    [Required, RegularExpression(@"^(010|011|012|015)\d{8}$")] public string Phone { get; set; } = "";
    [Required] public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-20);
    public Gender Gender { get; set; }
    [Required] public string BuildingNumber { get; set; } = "";
    [Required, StringLength(30)] public string Street { get; set; } = "";
    [Required, StringLength(30)] public string City { get; set; } = "";
    public string? Photo { get; set; }
    public IFormFile? PhotoUpload { get; set; }
    [Range(1, 300)] public double Height { get; set; }
    [Range(1, 500)] public double Weight { get; set; }
    [Required] public string BloodType { get; set; } = "";
    public string? Note { get; set; }
}

public class TrainerViewModel
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, RegularExpression(@"^(010|011|012|015)\d{8}$")] public string Phone { get; set; } = "";
    [Required] public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-25);
    public Gender Gender { get; set; }
    [Required] public string BuildingNumber { get; set; } = "";
    [Required, StringLength(30)] public string Street { get; set; } = "";
    [Required, StringLength(30)] public string City { get; set; } = "";
    [Required] public Specialties Specialties { get; set; }
}

public class SessionViewModel
{
    public int Id { get; set; }
    [Required] public string Description { get; set; } = "";
    [Range(1, 25)] public int Capacity { get; set; } = 10;
    [Required] public DateTime StartDate { get; set; } = DateTime.Now.AddDays(1);
    [Required] public DateTime EndDate { get; set; } = DateTime.Now.AddDays(1).AddHours(1);
    [Required] public int TrainerId { get; set; }
    [Required] public int CategoryId { get; set; }
}

public class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required, StringLength(50)] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] public string LastName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
}
