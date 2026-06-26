using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectTracker.Api.Infrastructure.RequestDtos.Auth;
using ProjectTracker.Api.Infrastructure.ResponseDtos.Auth;
using ProjectTracker.Api.Services;
using ProjectTracker.Core.Models;
using ProjectTracker.Core.Models.Other;
using ProjectTracker.Core.Persistance;
using ProjectTracker.Core.Services;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace ProjectTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UsersService _userService;
    private readonly AuthService _authService;
    private readonly AppDbContext _dbContext;
    public AuthController(UsersService userService, AuthService authService, AppDbContext context)
    {
        _userService = userService;
        _authService = authService;
        _dbContext = context;
    }

    [HttpPost]
    [Route("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest model)
    {
        ValidationResult result = new RegisterRequestValidator().Validate(model);
        if (!result.IsValid)
        {
            return BadRequest(ResultSetGenerator<RegisterRequest>.Failure(model, result));
        }

        if ((await _userService.GetAllAsync())
            .Any(u => u.Username == model.Username))
        {
            return Conflict(ResultSetGenerator<RegisterRequest>.Failure(model, new List<ResultSetError>
            {
                new ResultSetError
                {
                    Name = "Username",
                    Mesages = new List<string> { "Username already exists." }
                }
            }));
        }

        User user = new User
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Username = model.Username,
            Email = model.Email,
            Role = Role.User
        };
        
        user.PasswordHash = AuthService.HashPassword(user, model.Password);

        string token = await _authService.Register(user);
        return Ok(ResultSetGenerator<AuthResponse>.Success(new AuthResponse
        {
            AccessToken = token
        }));
    }

    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest model)
    {
        ValidationResult result = new AuthRequestValidator().Validate(model);
        if (!result.IsValid)
        {
            return BadRequest(ResultSetGenerator<AuthRequest>.Failure(model, result));
        }

        User user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username ==  model.Username);

        if (user == null)
        {
            return Unauthorized(ResultSetGenerator<AuthRequest>.Failure(model, new List<ResultSetError>
            {
                new ResultSetError
                {
                    Name = "Authentication",
                    Mesages = new List<string> { "Invalid username." }
                }
            }));
        }

        string token = _authService.Login(user, model.Password);
        if (token == null)
        {
            return Unauthorized(ResultSetGenerator<AuthRequest>.Failure(model, new List<ResultSetError>
            {
                new ResultSetError
                {
                    Name = "Authentication",
                    Mesages = new List<string> { "Invalid password for specified username." }
                }
            }));
        }
        string refreshToken = _authService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _userService.UpdateAsync(user);

        return Ok(ResultSetGenerator<AuthResponse>.Success(new AuthResponse
        {
            AccessToken = token,
            RefreshToken = refreshToken,
        }));
    }
    [HttpPost]
    [Route("register/admin")]
    public async Task<IActionResult> RegisterAdmin([FromBody] RegisterRequest model)
    {
        ValidationResult result = new RegisterRequestValidator().Validate(model);
        if (!result.IsValid)
        {
            return BadRequest(ResultSetGenerator<RegisterRequest>.Failure(model, result));
        }

        if ((await _userService.GetAllAsync())
            .Any(u => u.Username == model.Username))
        {
            return Conflict(ResultSetGenerator<RegisterRequest>.Failure(model, new List<ResultSetError>
            {
                new ResultSetError
                {
                    Name = "Username",
                    Mesages = new List<string> { "Username already exists." }
                }
            }));
        }

        User user = new User
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Username = model.Username,
            Email = model.Email,
            Role = Role.Admin
        };

        user.PasswordHash = AuthService.HashPassword(user, model.Password);

        string token = await _authService.Register(user);
        return Ok(ResultSetGenerator<AuthResponse>.Success(new AuthResponse
        {
            AccessToken = token
        }));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequestDto dto)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.RefreshToken == dto.RefreshToken);

        if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
            return Unauthorized();

        var newAccessToken = _authService.CreateToken(user);
        var newRefreshToken = _authService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _dbContext.SaveChangesAsync();

        return Ok(new AuthResponse { AccessToken = newAccessToken, RefreshToken = newRefreshToken });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _dbContext.Users.FindAsync(userId);

        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _dbContext.SaveChangesAsync();
        }

        return NoContent();
    }
}
