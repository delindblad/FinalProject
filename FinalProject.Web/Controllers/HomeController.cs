using FinalProject.Lib;
using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using FinalProject.Web.Models;
using FinalProject.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace FinalProject.Web.Controllers;

//[Authorize(Roles = "User")]
public class HomeController : Controller
{
    readonly ApiFront _api = new ApiFront(System.Environment.GetEnvironmentVariable("API_URI")!);
    public async Task<IActionResult> Index()
    {
        IEnumerable<Session>? sessions = await _api.GetSessionsAsync();
        var index = new IndexModel(sessions);
        return View(index);
    }
    
    public IActionResult Test()
    {
        return View();
    }
    
    public async Task<IActionResult> Sessions()
    {
        var sessions = await _api.GetSessionsAsync();
        return View(sessions);
    }
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<IActionResult> MySessions(string id)
    {
        var sessions = await _api.GetSessionsByUserCommited(id);
        return View(sessions);
    }
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<IActionResult> JoinSession(long id)
    {
        var session = await _api.GetSessionAsync(id);
        return View();
    }
    [Authorize(Roles = "Admin, Manager, User")]
    [HttpPost, ActionName("JoinSession")]
    public async Task<IActionResult> JoinSessionConfirmed(long id)
    {
        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        Commitment commitment = new Commitment(0,id, userId!);
        var result = await _api.AddCommitmentAsync(commitment);
        return Redirect($"/Home/MySessions/{User.FindFirstValue(ClaimTypes.NameIdentifier)}");
    }
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<IActionResult> WithdrawFromSession(long id)
    {
        var session = await _api.GetSessionAsync(id);
        return View();
    }
    [Authorize(Roles = "Admin, Manager, User")]
    [HttpPost, ActionName("WithdrawFromSession")]
    public async Task<IActionResult> WithdrawFromSessionConfirmed(long id)
    {
        Commitment? commitment = await _api.GetCommitmentBySidAndUidAsync(id, User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "");
        var result = await _api.DeleteCommitmentAsync(commitment!.Id);
        return Redirect($"/Home/MySessions/{User.FindFirstValue(ClaimTypes.NameIdentifier)}");
        //return RedirectToAction("MySessions" + User.FindFirstValue(ClaimTypes.NameIdentifier));
        ;
    }
    [Authorize(Roles = "Admin, Manager, User")]
    public async Task<IActionResult> ViewSession(long id)
    {   
        Session? session = await _api.GetSessionAsync(id);
        IEnumerable<UserInfo>? infos = await _api.GetUsersCommitedToAsync(id);
        UserSessionInfo userSessionInfo = new UserSessionInfo(infos, session);
        return View(userSessionInfo);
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