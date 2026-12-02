using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Entities;
using GymManagementSystem.DAL.Repositories;
using GymManagementSystem.PL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.PL.Controllers;

[Authorize]
public class SessionController(SessionService sessions, IUnitOfWork u) : Controller
{
    public async Task<IActionResult> Index() => View(await sessions.GetAllAsync());

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Trainers = new SelectList(await u.Trainers.GetAllAsync(), "Id", "Name");
        ViewBag.Categories = new SelectList(await u.Categories.GetAllAsync(), "Id", "CategoryName");
        return View(new SessionViewModel());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SessionViewModel vm)
    {
        if (!ModelState.IsValid) return await Create();

        var session = new Session
        {
            Description = vm.Description,
            Capacity = vm.Capacity,
            StartDate = vm.StartDate,
            EndDate = vm.EndDate,
            TrainerId = vm.TrainerId,
            CategoryId = vm.CategoryId
        };
        var error = await sessions.CreateAsync(session);
        if (error is not null)
        {
            ModelState.AddModelError("", error);
            return await Create();
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id) => await sessions.GetByIdAsync(id) is { } session ? View(session) : NotFound();

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var session = await sessions.GetByIdAsync(id);
        if (session is null) return NotFound();

        ViewBag.Trainers = new SelectList(await u.Trainers.GetAllAsync(), "Id", "Name", session.TrainerId);
        ViewBag.Categories = new SelectList(await u.Categories.GetAllAsync(), "Id", "CategoryName", session.CategoryId);
        return View(new SessionViewModel
        {
            Id = session.Id,
            Description = session.Description,
            Capacity = session.Capacity,
            StartDate = session.StartDate,
            EndDate = session.EndDate,
            TrainerId = session.TrainerId,
            CategoryId = session.CategoryId
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SessionViewModel vm)
    {
        if (!ModelState.IsValid) return await Edit(vm.Id);

        var session = new Session
        {
            Id = vm.Id,
            Description = vm.Description,
            Capacity = vm.Capacity,
            StartDate = vm.StartDate,
            EndDate = vm.EndDate,
            TrainerId = vm.TrainerId,
            CategoryId = vm.CategoryId
        };
        var error = await sessions.UpdateAsync(session);
        if (error is not null)
        {
            ModelState.AddModelError("", error);
            return await Edit(vm.Id);
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id) => await sessions.GetByIdAsync(id) is { } session ? View(session) : NotFound();

    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await sessions.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
