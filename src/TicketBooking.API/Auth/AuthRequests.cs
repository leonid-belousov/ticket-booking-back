using System.ComponentModel.DataAnnotations;

namespace TicketBooking.API.Auth;

public record RegisterRequest(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [Required, EmailAddress, MaxLength(320)]
    string Email,
    [Required, MinLength(8), MaxLength(120)]
    string Password
);

public record LoginRequest([Required] string Email, [Required] string Password);