using FinalProject.Lib;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FinalProject.Web.Models;
using Microsoft.AspNetCore.Authorization;

namespace FinalProject.Web.Controllers;

//[Authorize(Roles = "User")]
public class HomeController : Controller
{
    readonly ApiFront _api = new ApiFront(System.Environment.GetEnvironmentVariable("API_URI")!);
    public IActionResult Index()
    {
        return View();
    }
    
    public IActionResult Test()
    {
        return View();
    }
    
    public async Task<IActionResult> Sessions()
    {
        var organizers = await _api.GetSessionsAsync();
        return View(organizers);
    }
    
    public IActionResult Blazor()
    {
        return View("_Host");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}