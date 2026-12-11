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

//Orgainzer operations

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

        return organizer == null ? Results.NotFound() : Results.Ok(organizer);
    })
    .WithName("GetOrganizer");

app.MapPost("organizers/add", async (Organizer organizer) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "INSERT INTO organizers (name, description) VALUES (@name, @description)";

        try
        {
            await connection.ExecuteAsync(sql, new { organizer.Name, organizer.Description });
        }
        catch (Exception e)
        {
            return Results.Conflict($"Failed to create new user info with id: {organizer.Id}");
        }

        return Results.Created($"Id: {organizer.Id}", organizer);
    })
    .WithName("CreateOrganizer");

app.MapPut("organizers/update", async (Organizer organizer) =>
    {
        var connection = new NpgsqlConnection(connectionString);
        string sql = "UPDATE organizers SET name = @name, description = @description WHERE id = @id";
        
        try
        {
            await connection.ExecuteAsync(sql, new { organizer.Name, organizer.Description, organizer.Id });
        }
        catch (Exception e)
        {
            return Results.Conflict($"Failed to update user info with id: {organizer.Id}");
        }
        return Results.Created($"Id: {organizer.Id}", organizer);
    })
    .WithName("UpdateOrganizer");

app.MapDelete("organizers/delete", async (Organizer organizer) =>
    {
    var connection = new NpgsqlConnection(connectionString);
        string sql = "DELETE from organizers where id = @id";
        try
        {
            await connection.ExecuteAsync(sql, new { organizer.Id });
        }
        catch (Exception e)
        {
            return Results.NotFound($"Failed to delete user info with id: {organizer.Id}");
        }
        return Results.NoContent();
    })
    .WithName("DeleteOrganizer");

//Userinfo operation

app.MapPost("userinfo/add/", async (UserInfo info) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "insert into userinfo (id, firstname, lastname, description, email, friends )  values  (@id, @firstname, @lastname, @description, @email, @friends)";
        try
        {
            await connection.ExecuteAsync(sql, new { info.Id, info.FirstName, info.LastName, info.Description, info.Email,
                friends = info.Friends});
        }
        catch (Exception e)
        {
            return Results.Conflict($"Failed to create new user info with id: {info.Id}");
        }

        return Results.Created($"Id: {info.Id}", info);
        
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

app.MapGet("/userinfo/list/byid/{id}",  async (long id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM userinfo where id = @id";
        var info = await connection.QueryFirstOrDefaultAsync<UserInfo>(sql, new { id });

        return info == null ? Results.NotFound() : Results.Ok(info);
    })
    .WithName("GetUserInfoById");

//Session operations

app.MapGet("/sessions/list",  async () =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM sessions";
        var sessions = await connection.QueryAsync<Session>(sql);

        return sessions;
    })
    .WithName("GetSessions");


app.MapGet("/sessions/list/byid/{id}",  async (long id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM sessions where id = @id";
        var sessions = await connection.QueryAsync<Session>(sql, new {id});

        return sessions == null ? Results.NotFound() : Results.Ok(sessions);
    })
    .WithName("GetSessionsById");


app.MapGet("/sessions/commitedbyuser/{id}",  async (long id) =>
    {   
        
        var connection = new NpgsqlConnection(connectionString);
        //Get the commitments for the id
        string sql = "select * from sessions where id in (select sessionid from commitments where userid = @id);";
        var sessions = await connection.QueryAsync<Session>(sql, new {id});
       

        return sessions == null ? Results.NotFound() : Results.Ok(sessions);
    })
    .WithName("GetSessionsCommitedByUser");





//Commitment operations

app.MapGet("/commitments/list",  async () =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM commitments";
        var commitments = await connection.QueryAsync<Commitment>(sql);

        return commitments;
    })
    .WithName("GetCommitments");


app.MapGet("/commitments/list/byid/{id}",  async (long id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM commitments where id = @id";
        var commitments = await connection.QueryAsync<Commitment>(sql, new {id});

        return commitments;
    })
    .WithName("GetCommitmentsById");

app.MapGet("/commitments/list/byuid/{userid}",  async (long userid) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM commitments where userid = @userid";
        var commitments = await connection.QueryAsync<Commitment>(sql, new {userid});

        return commitments;
    })
    .WithName("GetCommitmentsByUserId");


app.MapGet("/commitments/list/bysid/{sessionid}",  async (long sessionid) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM commitments where sessionid = @sessionid";
        var commitments = await connection.QueryAsync<Commitment>(sql, new {sessionid});

        return commitments;
    })
    .WithName("GetCommitmentsBySessionId");

app.MapGet("/commitments/byUser/{id}",  async (long id) =>
    {   
        var connection = new NpgsqlConnection(connectionString);
        string sql = "SELECT * FROM commitments where userid = @id";
        var commitments = await connection.QueryAsync<Commitment>(sql, new {id});

        return commitments;
    })
    .WithName("GetCommitmentsByUser");

app.Run();

