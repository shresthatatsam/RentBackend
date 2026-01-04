using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rent.Application.Services;
using Rent.Data;
using Rent.Models;
using Rent.Models.Dtos.Requests;
using Rent.Models.Dtos.Responses;

namespace Rent.Controllers
{
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly JwtTokenService _jwtService;
        private readonly ApplicationDbContext _dbContext;
        public AuthController(
            UserManager<AppUser> userManager,
            JwtTokenService jwtService,
            ApplicationDbContext dbContext)
        {
            _userManager = userManager;
            _jwtService = jwtService;
            _dbContext = dbContext;
        }


        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto model)
        {
            // Check if email exists
            if (await _userManager.FindByEmailAsync(model.Email) != null)
                return BadRequest("Email already registered");

            // Start a transaction
            using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var user = new AppUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Address = model.Address ?? "",
                    FullName = model.FullName ?? "",
                    IsActive = true,
                    Document = "abc",
                    ProfilePictureUrl = "abc",
                    CreatedAt = DateTime.UtcNow
                };

                // Create user
                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded)
                    return BadRequest(result.Errors.Select(e => e.Description));

                // Assign role
                await _userManager.AddToRoleAsync(user, "User");

                // Commit transaction
                await transaction.CommitAsync();

                // Generate JWT
                var roles = await _userManager.GetRolesAsync(user);
                var token = _jwtService.GenerateToken(user, roles);

                return Ok(new AuthResponseDto
                {
                    Token = token,
                    Expiration = DateTime.UtcNow.AddHours(2),
                    User = new UserProfileResponseDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FullName = user.FullName,
                        ProfilePictureUrl = user.ProfilePictureUrl,
                        Roles = roles.ToList()

                    }
                });
            }
            catch
            {
                // Rollback if anything fails
                await transaction.RollbackAsync();
                return StatusCode(500, "Something went wrong during registration.");
            }
        }



        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null || !user.IsActive)
                return Unauthorized("Invalid credentials");

            var isValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isValid)
                return Unauthorized("Invalid credentials");

            user.LastLogin = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtService.GenerateToken(user, roles);

            return Ok(new AuthResponseDto
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddHours(2),
                User = new UserProfileResponseDto
                {
                    Id = user.Id,
                    Email = user.Email!,
                    FullName = user.FullName,
                    ProfilePictureUrl = user.ProfilePictureUrl,
                    Roles = roles.ToList()
                }
            });
        }
    }
}
