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



app.MapGet("/organizers/list",  async () =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM organizers";
        var organizers = await connection.QueryAsync<Organizer>(sql);

        return organizers;
    })
    .WithName("GetOrganizers");

app.MapGet("/organizers/list/{id}",  async (int id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM organizers where id = @id";
        var organizer = await connection.QuerySingleOrDefaultAsync<Organizer>(sql, new {id});

        return organizer;
    })
    .WithName("GetOrganizer");

app.MapPost("organizers/add", async (Organizer organizer) =>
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

app.MapPost("userinfo/add/", async (UserInfo info) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "insert into userinfo (id, firstname, lastname, description, email )  values  (@id, @firstname, @lastname, @description, @email)";
        int rowsAffected;
        try
        {
            rowsAffected = await connection.ExecuteAsync(sql, new { info.Id, info.FirstName, info.LastName, info.Description, info.Email });
        }
        catch (Exception e)
        {
            return Results.Conflict();
        }

        return Results.Ok(rowsAffected);
    })
    .WithName("AddUserInfo");

app.MapGet("/userinfo/list",  async () =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM userinfo";
        var info = await connection.QueryAsync<UserInfo>(sql);

        return info;
    })
    .WithName("GetUserInfo");

app.MapGet("/userinfo/list/{id}",  async (long id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM userinfo where id = @id";
        var info = await connection.QueryFirstOrDefaultAsync<UserInfo>(sql, new { id });

        return info;
    })
    .WithName("GetUserInfoById");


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
        string sql = "select * from sessions where id in (select sessionid from commitments where userid = @id);";
        var sessions = await connection.QueryAsync<Session>(sql, new {id});
       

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
