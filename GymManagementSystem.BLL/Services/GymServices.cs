using System.Text.RegularExpressions;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services;

public class MemberService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Member>> GetAllAsync() => await u.Members.Query().Include(x => x.HealthRecord).ToListAsync();
    public async Task<Member?> GetByIdAsync(int id) => await u.Members.Query().Include(x => x.HealthRecord).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<string?> CreateAsync(Member member, HealthRecord health)
    {
        if (!ValidEmail(member.Email)) return "A valid email is required.";
        if (!ValidPhone(member.Phone)) return "A valid Egyptian phone number is required.";
        if (await u.Members.Query().AnyAsync(x => x.Email == member.Email || x.Phone == member.Phone)) return "Email or phone already exists.";
        member.JoinDate = DateTime.Now;
        health.LastUpdate = DateTime.Now;
        member.HealthRecord = health;
        await u.Members.AddAsync(member);
        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> UpdateAsync(Member member)
    {
        if (!ValidEmail(member.Email) || !ValidPhone(member.Phone)) return "Invalid email or Egyptian phone number.";
        if (await u.Members.Query().AnyAsync(x => x.Id != member.Id && (x.Email == member.Email || x.Phone == member.Phone))) return "Email or phone already exists.";
        u.Members.Update(member); await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> DeleteAsync(int id)
    {
        var member = await u.Members.Query().Include(x => x.Bookings).FirstOrDefaultAsync(x => x.Id == id);
        if (member is null) return "Member not found.";
        if (member.Bookings.Any(x => x.Session != null && x.Session.StartDate > DateTime.Now)) return "Cannot delete a member with active bookings.";
        u.Members.Remove(member); await u.SaveChangesAsync(); return null;
    }
    public static bool ValidEmail(string email) => Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
    public static bool ValidPhone(string phone) => Regex.IsMatch(phone ?? "", @"^(010|011|012|015)\d{8}$");
}

public class TrainerService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Trainer>> GetAllAsync() => await u.Trainers.GetAllAsync();
    public async Task<Trainer?> GetByIdAsync(int id) => await u.Trainers.GetByIdAsync(id);
    public async Task<string?> CreateAsync(Trainer trainer)
    {
        if (!MemberService.ValidEmail(trainer.Email) || !MemberService.ValidPhone(trainer.Phone)) return "Invalid email or Egyptian phone number.";
        if (await u.Trainers.Query().AnyAsync(x => x.Email == trainer.Email || x.Phone == trainer.Phone)) return "Email or phone already exists.";
        trainer.HireDate = DateTime.Now;
        await u.Trainers.AddAsync(trainer); await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> UpdateAsync(Trainer trainer)
    {
        if (!MemberService.ValidEmail(trainer.Email) || !MemberService.ValidPhone(trainer.Phone)) return "Invalid email or Egyptian phone number.";
        u.Trainers.Update(trainer); await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> DeleteAsync(int id)
    {
        var trainer = await u.Trainers.Query().Include(x => x.Sessions).FirstOrDefaultAsync(x => x.Id == id);
        if (trainer is null) return "Trainer not found.";
        if (trainer.Sessions.Any(x => x.StartDate > DateTime.Now)) return "Cannot delete a trainer with future sessions.";
        u.Trainers.Remove(trainer); await u.SaveChangesAsync(); return null;
    }
}

public class SessionService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Session>> GetAllAsync() => await u.Sessions.Query().Include(x => x.Trainer).Include(x => x.Category).Include(x => x.Bookings).ToListAsync();
    public async Task<Session?> GetByIdAsync(int id) => await u.Sessions.Query().Include(x => x.Trainer).Include(x => x.Category).Include(x => x.Bookings).FirstOrDefaultAsync(x => x.Id == id);
    public async Task<string?> CreateAsync(Session session)
    {
        if (session.Capacity is < 1 or > 25) return "Capacity must be between 1 and 25.";
        if (session.EndDate <= session.StartDate) return "End date must be after start date.";
        if (!await u.Trainers.Query().AnyAsync(x => x.Id == session.TrainerId)) return "A valid trainer is required.";
        if (!await u.Categories.Query().AnyAsync(x => x.Id == session.CategoryId)) return "A valid category is required.";
        await u.Sessions.AddAsync(session); await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> UpdateAsync(Session session)
    {
        if (session.Capacity is < 1 or > 25 || session.EndDate <= session.StartDate) return "Invalid capacity or session dates.";
        u.Sessions.Update(session); await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> DeleteAsync(int id)
    {
        var session = await u.Sessions.GetByIdAsync(id);
        if (session is null) return "Session not found.";
        if (session.StartDate > DateTime.Now) return "Cannot delete a session with a future date.";
        u.Sessions.Remove(session); await u.SaveChangesAsync(); return null;
    }
}

public class PlanService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Plan>> GetAllAsync() => await u.Plans.GetAllAsync();
    public async Task<Plan?> GetByIdAsync(int id) => await u.Plans.GetByIdAsync(id);
    public async Task<string?> UpdateAsync(Plan plan)
    {
        if (plan.DurationDays is < 1 or > 365) return "Duration must be between 1 and 365 days.";
        var active = await u.Memberships.Query().AnyAsync(x => x.PlanId == plan.Id && x.EndDate > DateTime.Now);
        if (active) return "Cannot update a plan with active memberships.";
        u.Plans.Update(plan); await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> ToggleAsync(int id)
    {
        var plan = await u.Plans.GetByIdAsync(id); if (plan is null) return "Plan not found.";
        if (plan.IsActive && await u.Memberships.Query().AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now)) return "Cannot deactivate a plan with active memberships.";
        plan.IsActive = !plan.IsActive; u.Plans.Update(plan); await u.SaveChangesAsync(); return null;
    }
}

public class MembershipService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Membership>> GetAllAsync() => await u.Memberships.Query().Include(x => x.Member).Include(x => x.Plan).ToListAsync();
    public async Task<string?> CreateAsync(int memberId, int planId)
    {
        var member = await u.Members.GetByIdAsync(memberId); if (member is null) return "Member not found.";
        var plan = await u.Plans.GetByIdAsync(planId); if (plan is null) return "Plan not found.";
        if (!plan.IsActive) return "Only active plans can be assigned.";
        var now = DateTime.Now;
        if (await u.Memberships.Query().AnyAsync(x => x.MemberId == memberId && x.EndDate > now)) return "Member already has an active membership.";
        var membership = new Membership { MemberId = memberId, PlanId = planId, StartDate = now, EndDate = now.AddDays(plan.DurationDays) };
        await u.Memberships.AddAsync(membership); await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> CancelAsync(int memberId, int planId)
    {
        var membership = await u.Memberships.Query().Include(x => x.Plan).FirstOrDefaultAsync(x => x.MemberId == memberId && x.PlanId == planId);
        if (membership is null) return "Membership not found.";
        if (membership.EndDate <= DateTime.Now) return "Only active memberships can be deleted.";
        u.Memberships.Remove(membership); await u.SaveChangesAsync(); return null;
    }
}

public class BookingService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Booking>> GetAllAsync() => await u.Bookings.Query().Include(x => x.Member).Include(x => x.Session).ToListAsync();
    public async Task<string?> CreateAsync(int memberId, int sessionId)
    {
        var member = await u.Members.GetByIdAsync(memberId); if (member is null) return "Member not found.";
        var session = await u.Sessions.Query().Include(x => x.Bookings).FirstOrDefaultAsync(x => x.Id == sessionId);
        if (session is null) return "Session not found.";
        var now = DateTime.Now;
        if (session.StartDate <= now) return "Only future sessions can be booked.";
        if (!await u.Memberships.Query().AnyAsync(x => x.MemberId == memberId && x.EndDate > now)) return "An active membership is required.";
        if (session.Bookings.Count >= session.Capacity) return "Session is full.";
        if (await u.Bookings.Query().AnyAsync(x => x.MemberId == memberId && x.SessionId == sessionId)) return "Member already booked this session.";
        await u.Bookings.AddAsync(new Booking { MemberId = memberId, SessionId = sessionId, BookingDate = now, IsAttended = false });
        await u.SaveChangesAsync(); return null;
    }
    public async Task<string?> CancelAsync(int id)
    {
        var booking = await u.Bookings.Query().Include(x => x.Session).FirstOrDefaultAsync(x => x.Id == id);
        if (booking is null) return "Booking not found.";
        if (booking.Session.StartDate <= DateTime.Now) return "Only future bookings can be cancelled.";
        u.Bookings.Remove(booking); await u.SaveChangesAsync(); return null;
    }
}
