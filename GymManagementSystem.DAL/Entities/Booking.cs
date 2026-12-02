namespace GymManagementSystem.DAL.Entities;

public class Booking
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public int SessionId { get; set; }
    public Session Session { get; set; } = null!;
    public DateTime BookingDate { get; set; }
    public bool IsAttended { get; set; }
}
