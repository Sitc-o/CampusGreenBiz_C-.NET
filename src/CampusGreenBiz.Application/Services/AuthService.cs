using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CampusGreenBiz.Application.DTOs.Auth;
using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Enums;
using CampusGreenBiz.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CampusGreenBiz.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _config;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration config)
    {
        _unitOfWork = unitOfWork;
        _config = config;
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request)
    {
        var users = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
        var user = users.FirstOrDefault();

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return ApiResponse<AuthResponseDto>.ErrorResponse("Email hoặc mật khẩu không chính xác");
        }

        if (!user.IsActive)
        {
            return ApiResponse<AuthResponseDto>.ErrorResponse("Tài khoản đã bị khóa");
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config["JwtSettings:SecretKey"]!);
        var expiresAt = DateTime.UtcNow.AddHours(double.Parse(_config["JwtSettings:ExpiryInHours"]!));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            }),
            Expires = expiresAt,
            Issuer = _config["JwtSettings:Issuer"],
            Audience = _config["JwtSettings:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);

        return ApiResponse<AuthResponseDto>.SuccessResponse(new AuthResponseDto
        {
            Token = tokenHandler.WriteToken(token),
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.ToString(),
            ExpiresAt = expiresAt
        });
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request)
    {
        var existingUsers = await _unitOfWork.Users.FindAsync(u => u.Email == request.Email);
        if (existingUsers.Any())
        {
            return ApiResponse<AuthResponseDto>.ErrorResponse("Email đã tồn tại trong hệ thống");
        }

        var user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FullName = request.FullName,
            Phone = request.Phone,
            Role = UserRole.Customer
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        // Auto login after register
        return await LoginAsync(new LoginRequestDto { Email = request.Email, Password = request.Password });
    }
}
