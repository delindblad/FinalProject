using System.Collections;

namespace FinalProject.Lib;


public record UserInfo
{
    public UserInfo(string Id, string FirstName, string LastName,  string Email)
    {
        this.Id = Id;
        this.FirstName = FirstName;
        this.LastName = LastName;
        this.Email = Email;

    }
    
    public UserInfo()
    {

    }

    public string? Id { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Email { get; init; }


    
}




