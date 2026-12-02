using System.Text.Json;
using System.Text.Json.Serialization;
using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.PL.Data;

public static class GymDataSeeder
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task SeedAsync(GymDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Members.AnyAsync(cancellationToken) ||
            await db.Trainers.AnyAsync(cancellationToken) ||
            await db.Plans.AnyAsync(cancellationToken) ||
            await db.Sessions.AnyAsync(cancellationToken))
        {
            return;
        }

        var seedFilePath = Path.Combine(AppContext.BaseDirectory, "Data", "gym-seed-data.json");
        await using var stream = File.OpenRead(seedFilePath);
        var seedData = await JsonSerializer.DeserializeAsync<GymSeedData>(stream, JsonOptions, cancellationToken)
            ?? throw new InvalidDataException($"The seed data file '{seedFilePath}' is empty or invalid.");

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var membersBySeedId = seedData.Members.ToDictionary(member => member.Id);
        var trainersBySeedId = seedData.Trainers.ToDictionary(trainer => trainer.Id);
        var plansBySeedId = seedData.Plans.ToDictionary(plan => plan.Id);

        foreach (var member in seedData.Members)
        {
            member.Id = 0;
            if (member.HealthRecord is { } healthRecord)
            {
                healthRecord.Id = 0;
                healthRecord.MemberId = 0;
                healthRecord.Member = member;
            }
        }

        foreach (var trainer in seedData.Trainers)
            trainer.Id = 0;
        foreach (var plan in seedData.Plans)
            plan.Id = 0;

        db.Members.AddRange(seedData.Members);
        db.Trainers.AddRange(seedData.Trainers);
        db.Plans.AddRange(seedData.Plans);
        await db.SaveChangesAsync(cancellationToken);

        var sessionsBySeedId = seedData.Sessions.ToDictionary(session => session.Id);
        foreach (var session in seedData.Sessions)
        {
            session.Id = 0;
            session.Trainer = trainersBySeedId[session.TrainerId];
            session.TrainerId = session.Trainer.Id;
        }

        db.Sessions.AddRange(seedData.Sessions);
        await db.SaveChangesAsync(cancellationToken);

        foreach (var membership in seedData.Memberships)
        {
            membership.Id = 0;
            membership.Member = membersBySeedId[membership.MemberId];
            membership.MemberId = membership.Member.Id;
            membership.Plan = plansBySeedId[membership.PlanId];
            membership.PlanId = membership.Plan.Id;
        }

        foreach (var booking in seedData.Bookings)
        {
            booking.Id = 0;
            booking.Member = membersBySeedId[booking.MemberId];
            booking.MemberId = booking.Member.Id;
            booking.Session = sessionsBySeedId[booking.SessionId];
            booking.SessionId = booking.Session.Id;
        }

        db.Memberships.AddRange(seedData.Memberships);
        db.Bookings.AddRange(seedData.Bookings);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private sealed class GymSeedData
    {
        public List<Member> Members { get; init; } = [];
        public List<Trainer> Trainers { get; init; } = [];
        public List<Plan> Plans { get; init; } = [];
        public List<Session> Sessions { get; init; } = [];
        public List<Membership> Memberships { get; init; } = [];
        public List<Booking> Bookings { get; init; } = [];
    }
}
