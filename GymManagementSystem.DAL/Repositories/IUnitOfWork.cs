using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repositories;

public interface IUnitOfWork
{
    IRepository<Member> Members { get; }
    IRepository<Trainer> Trainers { get; }
    IRepository<HealthRecord> HealthRecords { get; }
    IRepository<Plan> Plans { get; }
    IRepository<Category> Categories { get; }
    IRepository<Session> Sessions { get; }
    IRepository<Booking> Bookings { get; }
    IRepository<Membership> Memberships { get; }
    Task<int> SaveChangesAsync();
}
