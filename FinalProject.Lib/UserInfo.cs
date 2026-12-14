using System.Collections;

namespace FinalProject.Lib;


public record UserInfo
{
    public UserInfo(string Id, string FirstName, string LastName, string Description, string Email, string[] Friends)
    {
        this.Id = Id;
        this.FirstName = FirstName;
        this.LastName = LastName;
        this.Description = Description;
        this.Email = Email;
        this.Friends = Friends;
    }
    
    public UserInfo()
    {

    }

    public string Id { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Description { get; init; }
    public string Email { get; init; }
    public string[] Friends { get; init; }

    
}




