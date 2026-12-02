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
        if (await u.Members.Query().AnyAsync(x => x.Email == member.Email || x.Phone == member.Phone)
            || await u.Trainers.Query().AnyAsync(x => x.Email == member.Email || x.Phone == member.Phone))
            return "Email or phone is already used by another member or trainer.";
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
        if (await u.Members.Query().AnyAsync(x => x.Id != member.Id && (x.Email == member.Email || x.Phone == member.Phone))
            || await u.Trainers.Query().AnyAsync(x => x.Email == member.Email || x.Phone == member.Phone))
            return "Email or phone is already used by another member or trainer.";

        var existingMember = await u.Members.Query().Include(x => x.HealthRecord).FirstOrDefaultAsync(x => x.Id == member.Id);
        if (existingMember is null) return "Member not found.";

        existingMember.Name = member.Name;
        existingMember.Email = member.Email;
        existingMember.Phone = member.Phone;
        existingMember.DateOfBirth = member.DateOfBirth;
        existingMember.Gender = member.Gender;
        existingMember.Address.BuildingNumber = member.Address.BuildingNumber;
        existingMember.Address.Street = member.Address.Street;
        existingMember.Address.City = member.Address.City;
        existingMember.Photo = member.Photo;

        if (member.HealthRecord is not null)
        {
            if (existingMember.HealthRecord is null)
            {
                existingMember.HealthRecord = member.HealthRecord;
                existingMember.HealthRecord.LastUpdate = DateTime.Now;
            }
            else
            {
                existingMember.HealthRecord.Height = member.HealthRecord.Height;
                existingMember.HealthRecord.Weight = member.HealthRecord.Weight;
                existingMember.HealthRecord.BloodType = member.HealthRecord.BloodType;
                existingMember.HealthRecord.Note = member.HealthRecord.Note;
                existingMember.HealthRecord.LastUpdate = DateTime.Now;
            }
        }

        await u.SaveChangesAsync();
        return null;
    }
    public async Task<string?> DeleteAsync(int id)
    {
        var member = await u.Members.Query().Include(x => x.Bookings).FirstOrDefaultAsync(x => x.Id == id);
        if (member is null) return "Member not found.";
        if (member.Bookings.Any(x => x.Session != null && x.Session.StartDate > DateTime.Now)) return "Cannot delete a member with active bookings.";
        u.Members.Remove(member);
        await u.SaveChangesAsync();
        return null;
    }
    public static bool ValidEmail(string email) => Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
    public static bool ValidPhone(string phone) => Regex.IsMatch(phone ?? "", @"^(010|011|012|015)\d{8}$");
}
