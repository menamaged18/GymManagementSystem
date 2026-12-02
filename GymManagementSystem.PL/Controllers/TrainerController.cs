using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;
public class TrainerController(TrainerService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());
    public IActionResult Create() => View(new TrainerViewModel());
    [HttpPost] public async Task<IActionResult> CreateTrainer(TrainerViewModel vm) { if (!ModelState.IsValid) return View("Create",vm); var t=new Trainer{Name=vm.Name,Email=vm.Email,Phone=vm.Phone,DateOfBirth=vm.DateOfBirth,Gender=vm.Gender,Address=new Address{BuildingNumber=vm.BuildingNumber,Street=vm.Street,City=vm.City},Specialties=vm.Specialties}; var error=await service.CreateAsync(t); if(error!=null){ModelState.AddModelError("",error);return View("Create",vm);} return RedirectToAction(nameof(Index)); }
    public async Task<IActionResult> Details(int id) => await service.GetByIdAsync(id) is { } x ? View(x) : NotFound();
    public async Task<IActionResult> Edit(int id) {var x=await service.GetByIdAsync(id); if(x is null)return NotFound();return View(new TrainerViewModel{Id=x.Id,Name=x.Name,Email=x.Email,Phone=x.Phone,DateOfBirth=x.DateOfBirth,Gender=x.Gender,BuildingNumber=x.Address.BuildingNumber,Street=x.Address.Street,City=x.Address.City,Specialties=x.Specialties});}
    [HttpPost] public async Task<IActionResult> Edit(TrainerViewModel vm) {if(!ModelState.IsValid)return View(vm);var t=new Trainer{Id=vm.Id,Name=vm.Name,Email=vm.Email,Phone=vm.Phone,DateOfBirth=vm.DateOfBirth,Gender=vm.Gender,Address=new Address{BuildingNumber=vm.BuildingNumber,Street=vm.Street,City=vm.City},Specialties=vm.Specialties};var error=await service.UpdateAsync(t);if(error!=null){ModelState.AddModelError("",error);return View(vm);}return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> Delete(int id)=>await service.GetByIdAsync(id) is { }x?View(x):NotFound();
    [HttpPost,ActionName("DeleteConfirmed")]public async Task<IActionResult> DeleteConfirmed(int id){await service.DeleteAsync(id);return RedirectToAction(nameof(Index));}
}
