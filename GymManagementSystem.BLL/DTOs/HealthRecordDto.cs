namespace GymManagementSystem.BLL.DTOs;

public class HealthRecordDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public double Height { get; set; }
    public double Weight { get; set; }
    public string BloodType { get; set; } = string.Empty;
    public string? Note { get; set; }
}
