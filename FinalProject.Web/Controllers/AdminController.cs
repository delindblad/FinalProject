using FinalProject.Lib;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Web.Controllers;
public class AdminController : Controller
{
    ApiFront _api = new ApiFront(System.Environment.GetEnvironmentVariable("API_URI")!);

    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> Index()
    {
        var organizers = await _api.GetOrganizersAsync();
        return View();
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ListOrganizers()
    {
        var organizers = await _api.GetOrganizersAsync();
        return View(organizers);
    }
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> ListSessions()
    {
        var organizers = await _api.GetSessionsAsync();
        return View(organizers);
    }
    
  

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateOrganizer()
    {
        return View();
    }
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateOrganizer([Bind("Id, Name, Description")] Organizer organizer)
    {
        if (ModelState.IsValid)
        {
            await _api.AddOrganizerAsync(organizer);
            return RedirectToAction("ListOrganizers");
        }
        return View(organizer);
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditOrganizer(long id)
    {
        var organizer = await _api.GetOrganizerByIdAsync(id);
        return View(organizer);
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> EditOrganizer([Bind("Id, Name, Description")] Organizer organizer)
    {
        if (ModelState.IsValid)
        {
            await _api.UpdateOrganizerAsync(organizer);
            return RedirectToAction("ListOrganizers");
        }
        return View(organizer);
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteOrganizer(long id)
    {
        var organizer = await _api.GetOrganizerByIdAsync(id);
        return View(organizer);
    }
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("DeleteOrganizer")]
    public async Task<IActionResult> DeleteOrganizerConfirmed(long id)
    {
        var result = await _api.DeleteOrganizationAsync(id);
        return RedirectToAction("ListOrganizers");
    }
    
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> CreateSession()
    {
        return View();
    }
    [Authorize(Roles = "Admin, Manager")]
    [HttpPost]
    public async Task<IActionResult> CreateSession([Bind("Id, Type, Starts, Ends, Slots, Description, Organizer, SessionDate")] Session session)
    {
        if (ModelState.IsValid)
        {
            Console.WriteLine($"Session: {session.Type} {session.Starts} {session.Ends} {session.Slots} {session.Description} {session.Organizer} {session.SessionDate} ");
            await _api.AddSessionAsync(session);
            return RedirectToAction("ListSessions");
        }
        return View(session);
    }
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> EditSession(long id)
    {
        var session = await _api.GetSessionAsync(id);
        return View(session);
    }
    [HttpPost]
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> EditSession([Bind("Id, Type, Starts, Ends, Slots, Description, Organizer, SessionDate")] Session session)
    {
         if (ModelState.IsValid)
         {
             await _api.UpdateSessionAsync(session);
             return RedirectToAction("ListSessions");
        }
         return View(session);
    }
    [Authorize(Roles = "Admin, Manager")]
    public async Task<IActionResult> DeleteSession(long id)
    {
        var session = await _api.GetSessionAsync(id);
        return View();
    }
    [Authorize(Roles = "Admin, Manager")]
    [HttpPost, ActionName("DeleteSession")]
    public async Task<IActionResult> DeleteSessionConfirmed(long id)
    {
        var result = await _api.DeleteSessionAsync(id);
        return RedirectToAction("ListSessions");
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ListUserInfo()
    {
        var info = await _api.GetUserInfosAsync();
        return View(info);
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUserInfo(string id)
    {
        var session = await _api.GetUserInfoAsync(id);
        return View();
    }
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("DeleteUserInfo")]
    public async Task<IActionResult> DeleteUserInfoConfirmed(string id)
    {
        var result = await _api.DeleteUserInfoAsync(id);
        return RedirectToAction("ListUserInfo");
    }
    
}

