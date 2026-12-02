using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services;

public class SessionService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Session>> GetAllAsync() => await u.Sessions.Query().Include(x => x.Trainer).Include(x => x.Category).Include(x => x.Bookings).ToListAsync();
    public async Task<Session?> GetByIdAsync(int id) => await u.Sessions.Query()
        .Include(x => x.Trainer)
        .Include(x => x.Category)
        .Include(x => x.Bookings)
            .ThenInclude(x => x.Member)
        .FirstOrDefaultAsync(x => x.Id == id);
    public async Task<string?> CreateAsync(Session session)
    {
        if (session.Capacity is < 1 or > 25) return "Capacity must be between 1 and 25.";
        if (session.EndDate <= session.StartDate) return "End date must be after start date.";
        if (!await u.Trainers.Query().AnyAsync(x => x.Id == session.TrainerId)) return "A valid trainer is required.";
        if (!await u.Categories.Query().AnyAsync(x => x.Id == session.CategoryId)) return "A valid category is required.";
        await u.Sessions.AddAsync(session);
        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> UpdateAsync(Session session)
    {
        if (session.Capacity is < 1 or > 25 || session.EndDate <= session.StartDate) return "Invalid capacity or session dates.";
        u.Sessions.Update(session);
        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> DeleteAsync(int id)
    {
        var session = await u.Sessions.GetByIdAsync(id);
        if (session is null) return "Session not found.";
        if (session.StartDate > DateTime.Now) return "Cannot delete a session with a future date.";
        u.Sessions.Remove(session);
        await u.SaveChangesAsync();
        return null;
    }
}
