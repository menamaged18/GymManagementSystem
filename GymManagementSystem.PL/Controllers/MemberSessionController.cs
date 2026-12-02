using GymManagementSystem.BLL.Services;
using GymManagementSystem.DAL.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.PL.Controllers;
public class MemberSessionController(BookingService bookings,IUnitOfWork u) : Controller
{
    public async Task<IActionResult> Index()=>View(await bookings.GetAllAsync());
    public async Task<IActionResult> Create(){ViewBag.Members=new SelectList(await u.Members.GetAllAsync(),"Id","Name");ViewBag.Sessions=new SelectList(await u.Sessions.Query().Where(x=>x.StartDate>DateTime.Now).ToListAsync(),"Id","Description");return View();}
    [HttpPost]public async Task<IActionResult> Create(int memberId,int sessionId){var e=await bookings.CreateAsync(memberId,sessionId);if(e!=null)TempData["Error"]=e;return RedirectToAction(nameof(Index));}
    [HttpPost]public async Task<IActionResult> Cancel(int id){await bookings.CancelAsync(id);return RedirectToAction(nameof(Index));}
    public async Task<IActionResult> GetMembersForUpcomingSession(int sessionId)=>View(await u.Bookings.Query().Where(x=>x.SessionId==sessionId&&x.Session.StartDate>DateTime.Now).Select(x=>x.Member).ToListAsync());
    public async Task<IActionResult> GetMembersForOngoingSessions()=>View(await u.Bookings.Query().Where(x=>x.Session.StartDate<DateTime.Now&&x.Session.EndDate>DateTime.Now).Select(x=>x.Member).Distinct().ToListAsync());
}
