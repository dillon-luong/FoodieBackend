using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;

public class RegisterRequest()
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public required string Username { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 8)]
    public required string Password { get; set; }
}

public class LoginRequest()
{
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }
}

public class AuthResponse()
{
    public required string Token { get; set; }
    public required string UserId { get; set; }
    public required string Username { get; set; }
}