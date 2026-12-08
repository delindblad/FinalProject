using Npgsql;
using Dapper;
using FinalProject.Lib;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};


app.MapGet("/organizers",  async () =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM organizers";
        var organizers = await connection.QueryAsync<Organizer>(sql);

        return organizers;
    })
    .WithName("GetOrganizers");

app.MapGet("/organizers/{id}",  async (int id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM organizers where id = @id";
        var organizer = await connection.QuerySingleOrDefaultAsync<Organizer>(sql, new {id});

        return organizer;
    })
    .WithName("GetOrganizer");

app.MapPost("organizers/", async (Organizer organizer) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "INSERT INTO organizers (name, description) VALUES (@name, @description)";
        int rowsAffected;
        try
        {
            rowsAffected = await connection.ExecuteAsync(sql, new { organizer.Name, organizer.Description });
        }
        catch (Exception e)
        {
            return Results.Conflict();
        }

        return Results.Ok(rowsAffected);
    })
    .WithName("CreateOrganizer");

app.MapGet("/sessions",  async () =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM sessions";
        var sessions = await connection.QueryAsync<Session>(sql);

        return sessions;
    })
    .WithName("GetSessions");

app.MapGet("/commitments",  async () =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM commitments";
        var commitments = await connection.QueryAsync<Commitment>(sql);

        return commitments;
    })
    .WithName("GetCommitments");

app.MapGet("/commitments/byUser/{id}",  async (long id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM commitments where userid = @id";
        var commitments = await connection.QueryAsync<Commitment>(sql, new {id});

        return commitments;
    })
    .WithName("GetCommitmentsByUser");

app.MapGet("/sessions/commitedbyuser/{id}",  async (long id) =>
    {   
        
        var connection = new NpgsqlConnection(connectionString);
        //Get the commitments for the id
        string sql = "SELECT * FROM commitments where userid = @id";
        var commitments = await connection.QueryAsync<Commitment>(sql, new {id});
        List<Session> sessions = new List<Session>();
        //Get all sessions the user has commited to
        foreach (var commitment in commitments)
        {
            var sql2 = "SELECT * FROM sessions where id = @id";
            var session = await connection.QueryFirstOrDefaultAsync<Session>(sql2, new {id = commitment.SessionId});
            if (session != null)
            {
                sessions.Add(session);
            }
        }

        return sessions;
    })
    .WithName("GetSessionsCommitedByUser");


app.Run();











// app.MapGet("/weatherforecast", () =>
//     {
//         var forecast = Enumerable.Range(1, 5).Select(index =>
//                 new WeatherForecast
//                 (
//                     DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
//                     Random.Shared.Next(-20, 55),
//                     summaries[Random.Shared.Next(summaries.Length)]
//                 ))
//             .ToArray();
//         return forecast;
//     })
//     .WithName("GetWeatherForecast");





// record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
// {
//     public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
// }
