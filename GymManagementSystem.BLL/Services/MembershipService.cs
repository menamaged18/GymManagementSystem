using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services;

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
        await u.Memberships.AddAsync(membership);
        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> CancelAsync(int memberId, int planId)
    {
        var membership = await u.Memberships.Query().Include(x => x.Plan).FirstOrDefaultAsync(x => x.MemberId == memberId && x.PlanId == planId);
        if (membership is null) return "Membership not found.";
        if (membership.EndDate <= DateTime.Now) return "Only active memberships can be deleted.";
        u.Memberships.Remove(membership);
        await u.SaveChangesAsync();
        return null;
    }
}
