using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;

namespace GymManagementSystem.DAL.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly GymDbContext _context;
    public UnitOfWork(GymDbContext context)
    {
        _context = context;
        Members = new Repository<Member>(context);
        Trainers = new Repository<Trainer>(context);
        HealthRecords = new Repository<HealthRecord>(context);
        Plans = new Repository<Plan>(context);
        Categories = new Repository<Category>(context);
        Sessions = new Repository<Session>(context);
        Bookings = new Repository<Booking>(context);
        Memberships = new Repository<Membership>(context);
    }
    public IRepository<Member> Members { get; }
    public IRepository<Trainer> Trainers { get; }
    public IRepository<HealthRecord> HealthRecords { get; }
    public IRepository<Plan> Plans { get; }
    public IRepository<Category> Categories { get; }
    public IRepository<Session> Sessions { get; }
    public IRepository<Booking> Bookings { get; }
    public IRepository<Membership> Memberships { get; }
    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
