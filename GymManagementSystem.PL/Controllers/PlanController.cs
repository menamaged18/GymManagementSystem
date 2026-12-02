using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;
public class PlanController(PlanService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());
    public async Task<IActionResult> Details(int id) => await service.GetByIdAsync(id) is {} x ? View(x) : NotFound();
    public async Task<IActionResult> Edit(int id) => await service.GetByIdAsync(id) is {} x ? View(x) : NotFound();
    [HttpPost] public async Task<IActionResult> Edit(Plan plan){var e=await service.UpdateAsync(plan);if(e!=null){ModelState.AddModelError("",e);return View(plan);}return RedirectToAction(nameof(Index));}
    [HttpPost] public async Task<IActionResult> Activate(int id){await service.ToggleAsync(id);return RedirectToAction(nameof(Index));}
}
