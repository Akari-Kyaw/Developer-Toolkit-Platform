using Microsoft.AspNetCore.Mvc;
using API.Models;
using API.Repositories;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepo;

    public AuthController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    [HttpPost("register")]
    public IActionResult Register(User user)
    {
        var normalizedEmail = user.Email.Trim().ToLowerInvariant();
        var existing = _userRepo.GetByEmail(normalizedEmail);

        if (existing != null)
            return BadRequest(new { message = "User already exists" });

        var newUser = new User
        {
            Username = user.Username.Trim(),
            Email = normalizedEmail,
            Password = user.Password
        };

        _userRepo.Add(newUser);

        return Ok(new { message = "Register successful" });
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = _userRepo.GetByEmail(normalizedEmail);

        if (user == null || user.Password != request.Password)
            return Unauthorized(new { message = "Invalid credentials" });

        return Ok(new
        {
            message = "Login successful",
            username = user.Username
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logout successful" });
    }
}