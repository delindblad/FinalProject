using System.Diagnostics;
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

    public ApiFront(string? uri)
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
            Console.WriteLine("Uri is null");
            System.Environment.Exit(-1);
        }
    }
    
    
    
    //Organizer operations
    public async Task<Organizer?> GetOrganizerByIdAsync(long id)
    {
        Organizer? organizer = null;
        string path = $"v1/organizers/list/byid/{id}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            organizer = await response.Content.ReadFromJsonAsync<Organizer>();
        }
        return organizer;
    }
    
    public async Task<IEnumerable<Organizer>?> GetOrganizersAsync()
    {
        IEnumerable<Organizer>? organizers = null;
        string path = $"v1/organizers/list/";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            organizers = await response.Content.ReadFromJsonAsync<IEnumerable<Organizer>>();
        }
        return organizers;
    }
    
    public async Task<IEnumerable<long>?> GetOrganizerIdsAsync()
    {
        IEnumerable<long>? organizers = null;
        string path = $"v1/organizers/listids/";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            organizers = await response.Content.ReadFromJsonAsync<IEnumerable<long>>();
        }
        return organizers;
    }
    
    public async Task<Uri?> AddOrganizerAsync(Organizer organizer)
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "v1/organizers/add/", organizer);
        response.EnsureSuccessStatusCode();

        //return URI of the created resource.
        return response.Headers.Location;
    }
    
    public async Task<string?> UpdateOrganizerAsync(Organizer? organizer)
    {
        Console.WriteLine($"Updating organizer with ID: {organizer?.Id} Name: {organizer?.Name} Description: {organizer?.Description}" );
        HttpResponseMessage response = await _client.PutAsJsonAsync(
            $"v1/organizers/update/{organizer.Id}", organizer);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
        //Return the updated organizer
        //return await GetOrganizerByIdAsync(organizer.Id);
    }
    
    public async Task<HttpStatusCode> DeleteOrganizationAsync(long id)
    {
        HttpResponseMessage response = await _client.DeleteAsync(
            $"v1/organizers/delete/{id}");
        return response.StatusCode;
    }

    public async Task<string> OrganizerIdToName(long id)
    {
        Organizer? organizer = await GetOrganizerByIdAsync(id);
        return organizer?.Name ?? "";
    }
    
    //Session operations
    
    public async Task<Session?> GetSessionAsync(long id)
    {
        Session? session = null;
        string path = $"v1/sessions/list/byid/{id}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            session = await response.Content.ReadFromJsonAsync<Session>();
        }
        return session;
    }
    
    public async Task<IEnumerable<Session>?> GetSessionsAsync()
    {
        IEnumerable<Session>? sessions = null;
        string path = $"v1/sessions/list/";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            sessions = await response.Content.ReadFromJsonAsync<IEnumerable<Session>>();
        }
        return sessions;
    }
    //Returns true if session has available slots
    public async Task<bool> SessionHasAvailableSlots(long id)
    {
        Session? session = await GetSessionAsync(id);
        string path = $"v1/sessions/list/byid/{id}";
        return session != null && (session.Slots > 0 ? true : false);
    }
    
    //Increment slots in session
    public async Task<bool> IncrementSessionSlot(long id)
    {
        Session? session = await GetSessionAsync(id);
        if (session == null)
        {
            return false;
        }
        session.Slots++; 
        await UpdateSessionAsync(session);
        return true;
    }
    
    public async Task<bool> DecrementSessionSlot(long id)
    {
        Session? session = await GetSessionAsync(id);
        if (session == null || session.Slots <= 0)
        {
            return false;
        }
        session.Slots--;
        await UpdateSessionAsync(session);
        return true;
    }
  
    //public record Session(long Id, string Type, TimeOnly Starts, TimeOnly Ends, int Slots, string Description, long Organizer, DateOnly SessionDate);
    public async Task<Uri?> AddSessionAsync(Session session)
    {
        //Console.WriteLine($"Adding session: {session.Id} {session.Type} {session.Starts} {session.Ends} {session.Slots} {session.Description} {session.Organizer} {session.SessionDate}");
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "v1/sessions/add/", session);
        response.EnsureSuccessStatusCode();

        //return URI of the created resource.
        return response.Headers.Location;
    }
    
    public async Task<string?> UpdateSessionAsync(Session session)
    {

        HttpResponseMessage response = await _client.PutAsJsonAsync(
            $"v1/sessions/update/{session.Id}", session);
        response.EnsureSuccessStatusCode();


        return await response.Content.ReadAsStringAsync();
    }
    
    public async Task<HttpStatusCode> DeleteSessionAsync(long id)
    {
        HttpResponseMessage response = await _client.DeleteAsync(
            $"v1/session/delete/{id}");
        return response.StatusCode;
    }
    
    //Get the sessions commited to by a user
    public async Task<IEnumerable<Session>?> GetSessionsByUserCommited(string userid)
    {
        IEnumerable<Session>? sessions = null;
        string path = $"/v1/sessions/list/byusercommited/{userid}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            sessions = await response.Content.ReadFromJsonAsync<IEnumerable<Session>>();
        }
        return sessions;
    }
    
    //Get sessions of organizer
    
    public async Task<IEnumerable<Session>?> GetSessionsByOrganizer(long orgid)
    {
        IEnumerable<Session>? sessions = null;
        string path = $"/v1/sessions/list/byorganizer/{orgid}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            sessions = await response.Content.ReadFromJsonAsync<IEnumerable<Session>>();
        }
        return sessions;
    }
    
    //Commitment operations
    
    public async Task<IEnumerable<Commitment>?> GetCommitmentsAsync()
    {
        IEnumerable<Commitment>? commitments = null;
        string path = $"v1/commitments/list/";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            commitments = await response.Content.ReadFromJsonAsync<IEnumerable<Commitment>>();
        }
        return commitments;
    }
    public async Task<Commitment?> GetCommitmentAsync(long id)
    {
        Commitment? commitment = null;
        string path = $"v1/commitments/list/byid/{id}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            commitment = await response.Content.ReadFromJsonAsync<Commitment>();
        }
        return commitment;
    }
    
  
    
    //Get by user id
    public async Task<Commitment?> GetCommitmentByUidAsync(string uid)
    {
        Commitment? commitment = null;
        string path = $"/v1/commitments/list/byuid/{uid}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            commitment = await response.Content.ReadFromJsonAsync<Commitment>();
        }
        return commitment;
    }
    
    //Get by session id
    
    public async Task<Commitment?> GetCommitmentBySidAsync(string sid)
    {
        Commitment? commitment = null;
        string path = $"/v1/commitments/list/bysid/{sid}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            commitment = await response.Content.ReadFromJsonAsync<Commitment>();
        }
        return commitment;
    }
    
    public async Task<Commitment?> GetCommitmentBySidAndUidAsync(long sid, string uid)
    {
        Commitment? commitment = null;
        string path = $"/v1/commitments/list/bysidanduid/{sid}/{uid}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            commitment = await response.Content.ReadFromJsonAsync<Commitment>();
        }
        return commitment;
    }
    
    
    public async Task<Uri?> AddCommitmentAsync(Commitment commitment)
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "v1/commitments/add/", commitment);
        response.EnsureSuccessStatusCode();
        await DecrementSessionSlot(commitment.SessionId);

        //return URI of the created resource.
        return response.Headers.Location;
    }
    
    public async Task<string?> UpdateCommitmentAsync(Commitment commitment)
    {

        HttpResponseMessage response = await _client.PutAsJsonAsync(
            $"v1/commitments/update/{commitment.Id}", commitment);
        response.EnsureSuccessStatusCode();


        return await response.Content.ReadAsStringAsync();
    }
    
    public async Task<HttpStatusCode> DeleteCommitmentAsync(long id)
    {
        Console.WriteLine($"Deleting commitment with id {id}");
        Commitment? commitment = await GetCommitmentAsync(id);
        Console.WriteLine($"Getting session with id {commitment!.SessionId}");
        Session? session = await GetSessionAsync(commitment!.SessionId);
        Console.WriteLine($"Got session with id {session!.Id}");
        HttpResponseMessage response = await _client.DeleteAsync(
            $"v1/commitments/delete/{id}");
        await IncrementSessionSlot(session!.Id);
        
        
        return response.StatusCode;
    }
    
    
    
    //User info operations
    
    public async Task<UserInfo?> GetUserInfoAsync(string id)
    {
        UserInfo? info = null;
        string path = $"v1/userinfo/list/byid/{id}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            info = await response.Content.ReadFromJsonAsync<UserInfo>();
        }
        return info;
    }
    
    public async Task<IEnumerable<UserInfo>?> GetUserInfosAsync()
    {
        IEnumerable<UserInfo>? infos = null;
        string path = $"v1/userinfo/list/";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            infos = await response.Content.ReadFromJsonAsync<IEnumerable<UserInfo>>();
        }
        return infos;
    }
    
    public async Task<Uri?> AddUserInfoAsync(UserInfo info)
    {
        HttpResponseMessage response = await _client.PostAsJsonAsync(
            "v1/userinfo/add/", info);
        
        response.EnsureSuccessStatusCode();

        //return URI of the created resource.
        return response.Headers.Location;
    }
    
    public async Task<string?> UpdateUserInfoAsync(UserInfo info)
    {

        HttpResponseMessage response = await _client.PutAsJsonAsync(
            $"v1/userinfo/update/{info.Id}", info);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
    
    public async Task<HttpStatusCode> DeleteUserInfoAsync(string id)
    {
        HttpResponseMessage response = await _client.DeleteAsync(
            $"v1/userinfo/delete/{id}");
        return response.StatusCode;
    }
    
    //Get users commited to a session
    public async Task<IEnumerable<UserInfo>?> GetUsersCommitedToAsync(long sessionId)
    {
        IEnumerable<UserInfo>? infos = null;
        string path = $"v1/userinfo/list/bycommitedtosession/{sessionId}";
        HttpResponseMessage response = await _client.GetAsync(path);
        if (response.IsSuccessStatusCode)
        {
            infos = await response.Content.ReadFromJsonAsync<IEnumerable<UserInfo>>();
        }
        return infos;
    }
    
    
}

