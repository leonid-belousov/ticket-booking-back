using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using TicketBooking.Domain.Entities;
using TicketBooking.Domain.Exceptions;
using TicketBooking.Infrastructure.Persistence;

namespace TicketBooking.API.Auth;

public class AuthService(AppDbContext db, IConfiguration configuration)
{
    public const string Issuer = "ticketbooking";

    private static readonly PasswordHasher<User> Hasher = new();

    public static SymmetricSecurityKey CreateKey(IConfiguration configuration) =>
        new(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]
                                   ?? throw new InvalidOperationException("Jwt:Key is not configured")));

    public async Task<string> RegisterAsync(RegisterRequest request,
        CancellationToken ct)
    {
        var user = new User()
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = Normalize(request.Email)
        };

        user.PasswordHash = Hasher.HashPassword(user, request.Password);
        db.Users.Add(user);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
                                           {
                                               SqlState: PostgresErrorCodes.UniqueViolation
                                           })
        {
            throw new DomainException("Email is already registered");
        }

        return CreateToken(user);
    }

    public async Task<string?> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email = Normalize(request.Email);
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(p => p.Email == email, ct);

        if (user is null || Hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        return CreateToken(user);
    }

    private string CreateToken(User user) =>
        new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor()
        {
            Issuer = Issuer,
            Audience = Issuer,
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString())]),
            Expires = DateTime.UtcNow.AddHours(1),
            SigningCredentials = new SigningCredentials(CreateKey(configuration),
                SecurityAlgorithms.HmacSha256)
        });

    private static string Normalize(string email) =>
        email.Trim().ToLowerInvariant();
}