using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services;

public class PlanService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Plan>> GetAllAsync() => await u.Plans.GetAllAsync();
    public async Task<Plan?> GetByIdAsync(int id) => await u.Plans.GetByIdAsync(id);
    public async Task<string?> UpdateAsync(Plan plan)
    {
        if (plan.DurationDays is < 1 or > 365) return "Duration must be between 1 and 365 days.";
        var active = await u.Memberships.Query().AnyAsync(x => x.PlanId == plan.Id && x.EndDate > DateTime.Now);
        if (active) return "Cannot update a plan with active memberships.";
        u.Plans.Update(plan);
        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> ToggleAsync(int id)
    {
        var plan = await u.Plans.GetByIdAsync(id); if (plan is null) return "Plan not found.";
        if (plan.IsActive && await u.Memberships.Query().AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now)) return "Cannot deactivate a plan with active memberships.";
        plan.IsActive = !plan.IsActive; u.Plans.Update(plan);
        await u.SaveChangesAsync();
        return null;
    }
}
