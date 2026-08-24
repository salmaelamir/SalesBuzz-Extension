using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SalesBuzzExtension.Api.Data;
using SalesBuzzExtension.Api.Models;

namespace SalesBuzzExtension.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("signup")]
    public async Task<IActionResult> SignUp(SignUpDto dto)
    {
        if (await _context.LoginUsers.AnyAsync(x => x.UserName == dto.UserName))
            return Conflict(new { message = "Username already exists." });

        var roleExists = await _context.Roles.AnyAsync(x => x.RoleID == dto.RoleID);
        if (!roleExists)
            return BadRequest(new { message = "RoleID must exist in HH_SA_Roles." });

        // loginusers.password is NVARCHAR(15) in the supplied SalesBuzz schema,
        // so keep the MVP compatible with the existing database format.
        var now = DateTime.UtcNow;
        var user = new LoginUser
        {
            UserName = dto.UserName.Trim(),
            Password = dto.Password,
            EncPassword = dto.Password,
            RoleID = dto.RoleID,
            BUID = string.IsNullOrWhiteSpace(dto.BUID) ? "C100" : dto.BUID,
            FullName = dto.FullName,
            Email = dto.Email,
            JobTitle = dto.JobTitle,
            InActive = 0,
            WillNotExpired = true,
            CreatedOn = now,
            CreatedBy = dto.UserName.Trim()
        };

        _context.LoginUsers.Add(user);
        _context.UserBUPermissions.Add(new UserBUPermission
        {
            UserID = user.UserName,
            BUID = user.BUID!,
            CreatedOn = now,
            CreatedBy = user.UserName
        });

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User registered successfully.",
            user.UserName,
            user.RoleID,
            user.BUID
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _context.LoginUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserName == dto.UserName);

        if (user is null || user.InActive != 0 || user.Password != dto.Password)
            return Unauthorized(new { message = "Invalid credentials or inactive account." });

        var token = GenerateJwtToken(user);

        return Ok(new
        {
            token,
            user = new
            {
                user.UserName,
                user.FullName,
                user.Email,
                user.RoleID,
                user.BUID
            }
        });
    }

    [HttpGet("me")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public IActionResult Me() => Ok(new
    {
        UserName = User.FindFirstValue(ClaimTypes.NameIdentifier),
        FullName = User.FindFirstValue(ClaimTypes.Name),
        RoleID = User.FindFirstValue(ClaimTypes.Role),
        BUID = User.FindFirstValue("BUID")
    });

    private string GenerateJwtToken(LoginUser user)
    {
        var key = _configuration["JWT:Key"] ?? throw new InvalidOperationException("JWT:Key is missing.");
        var issuer = _configuration["JWT:ValidIssuer"] ?? "SalesBuzzExtension";
        var audience = _configuration["JWT:ValidAudience"] ?? "SalesBuzzExtension";

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserName),
            new Claim(ClaimTypes.Name, user.FullName ?? user.UserName),
            new Claim(ClaimTypes.Role, user.RoleID),
            new Claim("BUID", user.BUID ?? "C100")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
