using System;

namespace OnGaki_Server.Models.AuthModels;

public record LoginRequest
(
    string Email,
    string Password
);
