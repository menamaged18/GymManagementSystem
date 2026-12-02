namespace GymManagementSystem.BLL.DTOs;

public class BookingDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int SessionId { get; set; }
    public DateTime BookingDate { get; set; }
    public bool IsAttended { get; set; }
}
