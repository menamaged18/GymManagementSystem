namespace GymManagementSystem.DAL.Entities;

public class Trainer : GymUser
{
    public Specialties Specialties { get; set; }
    public DateTime HireDate { get; set; }
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}

public enum Specialties { GeneralFitness, Yoga, Boxing, CrossFit }
