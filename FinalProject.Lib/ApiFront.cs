using System.Net.Http.Json;

namespace FinalProject.Lib;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
public class ApiFront
{
    private HttpClient _client = new HttpClient();

    public ApiFront(string uri)
    {
        // string? uri = "https://localhost:7258/"; //Environment.GetEnvironmentVariable("API_URI");
        //string? _uri = Environment.GetEnvironmentVariable("API_URI");
        if (uri != null)
        {
            _client.BaseAddress = new Uri(uri);
            _client.DefaultRequestHeaders.Accept.Clear();
            _client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }
        else
        {
            Console.WriteLine("API_URI environment variable is not set.");
            System.Environment.Exit(-1);
        }
    }
    
    public async Task<Organizer> GetOrganizerAsync(long index)
    {
        Organizer? organizer = null;
        string path = $"organizers/list/{index}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            organizer = await response.Content.ReadFromJsonAsync<Organizer>();
        }
        return organizer;
    }
    
    public async Task<IEnumerable<Organizer>> GetOrganizersAsync()
    {
        IEnumerable<Organizer>? organizers = null;
        string path = $"organizers/list/";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            organizers = await response.Content.ReadFromJsonAsync<IEnumerable<Organizer>>();
        }
        return organizers;
    }
}

