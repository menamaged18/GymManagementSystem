using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.BLL.Services;

public class TrainerService(IUnitOfWork u)
{
    public async Task<IReadOnlyList<Trainer>> GetAllAsync() => await u.Trainers.GetAllAsync();
    public async Task<Trainer?> GetByIdAsync(int id) => await u.Trainers.GetByIdAsync(id);
    public async Task<string?> CreateAsync(Trainer trainer)
    {
        if (!MemberService.ValidEmail(trainer.Email) || !MemberService.ValidPhone(trainer.Phone)) return "Invalid email or Egyptian phone number.";
        if (await u.Trainers.Query().AnyAsync(x => x.Email == trainer.Email || x.Phone == trainer.Phone)
            || await u.Members.Query().AnyAsync(x => x.Email == trainer.Email || x.Phone == trainer.Phone))
            return "Email or phone is already used by another member or trainer.";
        trainer.HireDate = DateTime.Now;
        await u.Trainers.AddAsync(trainer);
        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> UpdateAsync(Trainer trainer)
    {
        if (!MemberService.ValidEmail(trainer.Email) || !MemberService.ValidPhone(trainer.Phone)) return "Invalid email or Egyptian phone number.";
        if (await u.Trainers.Query().AnyAsync(x => x.Id != trainer.Id && (x.Email == trainer.Email || x.Phone == trainer.Phone))
            || await u.Members.Query().AnyAsync(x => x.Email == trainer.Email || x.Phone == trainer.Phone))
            return "Email or phone is already used by another member or trainer.";
        u.Trainers.Update(trainer);
        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> DeleteAsync(int id)
    {
        var trainer = await u.Trainers.Query().Include(x => x.Sessions).FirstOrDefaultAsync(x => x.Id == id);
        if (trainer is null) return "Trainer not found.";
        if (trainer.Sessions.Any(x => x.StartDate > DateTime.Now)) return "Cannot delete a trainer with future sessions.";
        u.Trainers.Remove(trainer);
        await u.SaveChangesAsync();
        return null;
    }
}
