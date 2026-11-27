using System;

namespace OnGaki_Server.Models;

public class UserModel
{
    public Guid Id {get; set;}
    public string Username {get; set;} = null!;
    public string? AvatarUrl {get; set;}
}
