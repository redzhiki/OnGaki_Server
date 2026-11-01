using System;

namespace OnGaki_Server.Models.AuthModels;

public record RegisterUserRequest
(
    string Email,
    string Phone,
    string Password,
    string Username,
    string CountryCode,
    DateTime Datebith
);
