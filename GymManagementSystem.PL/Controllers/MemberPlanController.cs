using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.PL.Controllers;
public class MemberPlanController(MembershipService memberships, IUnitOfWork u) : Controller
{
    public async Task<IActionResult> Index()=>View(await memberships.GetAllAsync());
    public async Task<IActionResult> Create(){ViewBag.Members=new SelectList(await u.Members.GetAllAsync(),"Id","Name");ViewBag.Plans=new SelectList(await u.Plans.Query().Where(x=>x.IsActive).ToListAsync(),"Id","Name");return View();}
    [HttpPost]public async Task<IActionResult> Create(int memberId,int planId){var e=await memberships.CreateAsync(memberId,planId);if(e!=null){TempData["Error"]=e;}return RedirectToAction(nameof(Index));}
    [HttpPost]public async Task<IActionResult> Cancel(int memberId,int planId){await memberships.CancelAsync(memberId,planId);return RedirectToAction(nameof(Index));}
}
