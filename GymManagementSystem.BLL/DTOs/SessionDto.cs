namespace GymManagementSystem.BLL.DTOs;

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
