namespace GymManagementSystem.DAL.Entities;

public class Category
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
