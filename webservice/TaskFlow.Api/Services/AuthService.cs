using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs.Auth;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;

    // --- Constructor
    public AuthService(AppDbContext context, TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    // Register
    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        var emailExists = await _context.Users.AnyAsync(u => u.Email == dto.Email!);
        if (emailExists) return null;

        var user = new User
        {
            Name = dto.Name!,
            Email = dto.Email!,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password!), 
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        
        var token = _tokenService.GenerateToken(user);
        return new AuthResponseDto(token, user.Name, user.Email);
    }

    // Login
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email!);

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password!, user.PasswordHash)) return null;

        var token = _tokenService.GenerateToken(user);
        return new AuthResponseDto(token, user.Name, user.Email);
    }
}