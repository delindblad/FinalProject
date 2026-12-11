using Microsoft.AspNetCore.Mvc;
using FinalProject.Lib;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using Duende.IdentityServer.Models;

namespace FinalProject.Web.Controllers;

public class APITest : Controller
{
     HttpClient client = new HttpClient();
     ApiFront _api = new ApiFront(System.Environment.GetEnvironmentVariable("API_URI")!);
     public APITest()
     {
         client.BaseAddress = new Uri("http://localhost:5052/");
         client.DefaultRequestHeaders.Accept.Clear();
         client.DefaultRequestHeaders.Accept.Add(
             new MediaTypeWithQualityHeaderValue("application/json"));
     }
    // GET
    public IActionResult Index()
    {
        return View();
    }
    
    public async Task<string> Welcome()
    {
        var o = await _api.GetOrganizersAsync();
        return o.Aggregate("", (current, organizer) => current + $"| {organizer.Id} {organizer.Name} {organizer.Description} |");
        //return $" Data: {o.Id} {o.Name} {o.Description}";
    }
    
    async Task<Organizer> GetOrganizerAsync(string path)
    {
        Organizer? organizer = null;
        HttpResponseMessage response = await client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            organizer = await response.Content.ReadFromJsonAsync<Organizer>();
        }
        return organizer;
    }
    async Task<IEnumerable<Organizer>> GetOrganizersAsync(string path)
    {
        IEnumerable<Organizer>? organizers = null;
        HttpResponseMessage response = await client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            organizers = await response.Content.ReadFromJsonAsync<IEnumerable<Organizer>>();
        }
        return organizers;
    }
}