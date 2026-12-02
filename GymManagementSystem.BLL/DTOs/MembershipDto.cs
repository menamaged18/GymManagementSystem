namespace GymManagementSystem.BLL.DTOs;

public class MembershipDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
