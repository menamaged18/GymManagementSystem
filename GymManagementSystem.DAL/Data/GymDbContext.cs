using GymManagementSystem.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.DAL.Data;

public class GymDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<HealthRecord> HealthRecords => Set<HealthRecord>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Membership> Memberships => Set<Membership>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<GymUser>(e =>
        {
            e.ToTable("GymUsers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.Property(x => x.Email).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Phone).HasMaxLength(11).IsRequired();
            e.HasIndex(x => x.Phone).IsUnique();
            e.Property(x => x.DateOfBirth).IsRequired();
            e.OwnsOne(x => x.Address, a =>
            {
                a.Property(x => x.BuildingNumber).IsRequired();
                a.Property(x => x.Street).HasMaxLength(30).IsRequired();
                a.Property(x => x.City).HasMaxLength(30).IsRequired();
            });
        });
        b.Entity<Member>().ToTable("Members");
        b.Entity<Member>().Property(x => x.JoinDate).HasDefaultValueSql("GETDATE()");
        b.Entity<Member>().HasOne(x => x.HealthRecord).WithOne(x => x.Member).HasForeignKey<HealthRecord>(x => x.MemberId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<Trainer>().ToTable("Trainers");
        b.Entity<Trainer>().Property(x => x.HireDate).HasDefaultValueSql("GETDATE()");
        b.Entity<Trainer>().Property(x => x.Specialties).IsRequired();

        b.Entity<HealthRecord>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.MemberId).IsUnique();
            e.Property(x => x.BloodType).HasMaxLength(5).IsRequired();
        });

        b.Entity<Plan>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.Property(x => x.Description).HasMaxLength(200);
            e.Property(x => x.Price).HasPrecision(10, 2);
            e.ToTable(t => t.HasCheckConstraint("CK_Plan_Duration", "DurationDays >= 1 AND DurationDays <= 365"));
        });

        b.Entity<Category>().Property(x => x.CategoryName).HasMaxLength(20).IsRequired();

        b.Entity<Session>(e =>
        {
            e.Property(x => x.Description).IsRequired();
            e.HasOne(x => x.Trainer).WithMany(x => x.Sessions).HasForeignKey(x => x.TrainerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Category).WithMany(x => x.Sessions).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Session_Capacity", "Capacity >= 1 AND Capacity <= 25");
                t.HasCheckConstraint("CK_Session_EndDate", "EndDate > StartDate");
            });
        });

        b.Entity<Booking>(e =>
        {
            e.Property(x => x.BookingDate).HasDefaultValueSql("GETDATE()");
            e.Property(x => x.IsAttended).HasDefaultValue(false);
            e.HasIndex(x => new { x.MemberId, x.SessionId }).IsUnique();
            e.HasOne(x => x.Member).WithMany(x => x.Bookings).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Session).WithMany(x => x.Bookings).HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Membership>(e =>
        {
            e.Property(x => x.StartDate).HasDefaultValueSql("GETDATE()");
            e.HasOne(x => x.Member).WithMany(x => x.Memberships).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Plan).WithMany(x => x.Memberships).HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Category>().HasData(
            new Category { Id = 1, CategoryName = "Cardio" },
            new Category { Id = 2, CategoryName = "Strength Training" },
            new Category { Id = 3, CategoryName = "Yoga" },
            new Category { Id = 4, CategoryName = "Boxing" },
            new Category { Id = 5, CategoryName = "CrossFit" });
    }
}
