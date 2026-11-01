using System;

namespace OnGaki_Server.Services.AuthServices;

public class AuthSettings
{
    public TimeSpan Expires {get; set;}
    public string SecretKey {get; set;}
}
