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
