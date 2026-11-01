using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using OnGaki_Server.Models.AuthModels;
using OnGaki_Server.ModelsDB;

namespace OnGaki_Server.Services.AuthServices;

public class AccountService(JwtService jwtService)
{
    public async Task<bool> Register(RegisterUserRequest request)
    {
        var account = new User
        {
            Email = request.Email,
            Phone = request.Phone,
            Username = request.Phone,
            CountryCode = request.CountryCode,
            RoleId = 1,
            IsActive = true,
            Datebirth = DateOnly.FromDateTime(request.Datebith)
        };

        var passwordHasher = new PasswordHasher<User>().HashPassword(account, request.Password);
        account.PasswordHash = passwordHasher;

        using (OnGakiDbContext db = new OnGakiDbContext())
        {
            try
            {
                db.Add(account);
                db.SaveChanges();
                Console.WriteLine("User registrated");
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error registration on server: {ex}");
                return false;
            }
        }
    }

    public async Task<string> Login(string Email, string Password)
    {
        using (OnGakiDbContext db = new OnGakiDbContext())
        {
            try
            {
                User userLogin = await db.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == Email);
                if (userLogin == null)
                {
                    throw new Exception("Not founded");
                }

                var result = new PasswordHasher<User>()
                    .VerifyHashedPassword(userLogin, userLogin.PasswordHash, Password);

                if (result == PasswordVerificationResult.Success)
                {
                    return jwtService.GenerateToken(userLogin);
                }
                else
                {
                    throw new Exception("Unauthorized");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }
    }

}
