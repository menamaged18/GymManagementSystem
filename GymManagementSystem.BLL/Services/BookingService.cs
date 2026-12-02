using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services;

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
        u.Bookings.Remove(booking);
        await u.SaveChangesAsync();
        return null;
    }
}
