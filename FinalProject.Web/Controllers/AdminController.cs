using FinalProject.Lib;
using Microsoft.AspNetCore.Mvc;

namespace FinalProject.Web.Controllers;

public class AdminController : Controller
{
    ApiFront _api = new ApiFront(System.Environment.GetEnvironmentVariable("API_URI")!);

    // GET
    public async Task<IActionResult> Index()
    {
        var organizers = await _api.GetOrganizersAsync();
        return View(organizers);
    }
    
  

    
    public async Task<IActionResult> Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create([Bind("Id, Name, Description")] Organizer organizer)
    {
        if (ModelState.IsValid)
        {
            await _api.AddOrganizerAsync(organizer);
            return RedirectToAction(nameof(Index));
        }
        return View(organizer);
    }
    
    public async Task<IActionResult> Edit(long id)
    {
        var organizer = await _api.GetOrganizerByIdAsync(id);
        return View(organizer);
    }
    [HttpPost]

    public async Task<IActionResult> Edit([Bind("Id, Name, Description")] Organizer organizer)
    {
        if (ModelState.IsValid)
        {
            await _api.UpdateOrganizerAsync(organizer);
            return RedirectToAction(nameof(Index));
        }
        return View(organizer);
    }
    
    public async Task<IActionResult> Delete(long id)
    {
        var organizer = await _api.GetOrganizerByIdAsync(id);
        return View(organizer);
    }
    
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(long id)
    {
        var result = await _api.DeleteOrganizationAsync(id);
        return RedirectToAction("Index");
    }
}