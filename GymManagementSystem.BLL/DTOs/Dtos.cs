using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.BLL.DTOs;

public class MemberDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();
    public string? Photo { get; set; }
    public DateTime JoinDate { get; set; }
}

public class HealthRecordDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public double Height { get; set; }
    public double Weight { get; set; }
    public string BloodType { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public class TrainerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public Address Address { get; set; } = new();
    public Specialties Specialties { get; set; }
}

public class SessionDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TrainerId { get; set; }
    public int CategoryId { get; set; }
}

public class PlanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}

public class MembershipDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class BookingDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int SessionId { get; set; }
    public DateTime BookingDate { get; set; }
    public bool IsAttended { get; set; }
}
