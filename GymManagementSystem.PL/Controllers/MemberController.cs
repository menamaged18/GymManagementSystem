using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

public class MemberController(MemberService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());
    public IActionResult Create() => View(new MemberViewModel());
    [HttpPost] public async Task<IActionResult> CreateMember(MemberViewModel vm)
    {
        if (!ModelState.IsValid) return View("Create", vm);
        var member = new Member { Name=vm.Name, Email=vm.Email, Phone=vm.Phone, DateOfBirth=vm.DateOfBirth, Gender=vm.Gender, Address=new Address {BuildingNumber=vm.BuildingNumber, Street=vm.Street, City=vm.City}, Photo=vm.Photo };
        var health = new HealthRecord { Height=vm.Height, Weight=vm.Weight, BloodType=vm.BloodType, Note=vm.Note };
        var error = await service.CreateAsync(member, health); if (error != null) { ModelState.AddModelError("", error); return View("Create", vm); }
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> MemberDetails(int id) => await service.GetByIdAsync(id) is { } member ? View(member) : NotFound();
    public async Task<IActionResult> HealthRecordDetails(int id) => await service.GetByIdAsync(id) is { HealthRecord: { } record } ? View(record) : NotFound();
    public async Task<IActionResult> MemberEdit(int id) { var m = await service.GetByIdAsync(id); if (m is null) return NotFound(); return View(new MemberViewModel {Id=m.Id,Name=m.Name,Email=m.Email,Phone=m.Phone,DateOfBirth=m.DateOfBirth,Gender=m.Gender,BuildingNumber=m.Address.BuildingNumber,Street=m.Address.Street,City=m.Address.City,Photo=m.Photo}); }
    [HttpPost] public async Task<IActionResult> MemberEdit(MemberViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        var member = new Member {Id=vm.Id,Name=vm.Name,Email=vm.Email,Phone=vm.Phone,DateOfBirth=vm.DateOfBirth,Gender=vm.Gender,Address=new Address {BuildingNumber=vm.BuildingNumber,Street=vm.Street,City=vm.City},Photo=vm.Photo};
        var error = await service.UpdateAsync(member); if (error != null) { ModelState.AddModelError("", error); return View(vm); } return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id) => await service.GetByIdAsync(id) is { } member ? View(member) : NotFound();
    [HttpPost, ActionName("DeleteConfirmed")] public async Task<IActionResult> DeleteConfirmed(int id) { await service.DeleteAsync(id); return RedirectToAction(nameof(Index)); }
}
