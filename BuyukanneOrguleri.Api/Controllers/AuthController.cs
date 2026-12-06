
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using BuyukanneOrguleri.Api.Dtos;

namespace BuyukanneOrguleri.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AuthController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // Kullanıcı kayıt işlemi
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var user = new IdentityUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(
                user, dto.Password);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors.Select(
                    e => e.Description));
            }

            // Yeni kullanıcıya Customer rolü atama
            var roleResult = await _userManager.AddToRoleAsync(
                user, "Customer");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);

                return BadRequest(
                    "Kullanıcı rolü atanamadı.");
            }

            return Ok(new
            {
                Message = "Kayıt işlemi başarılı!"
            });
        }

        // Kullanıcı giriş işlemi
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(
                dto.Email);

            if (user == null)
            {
                return Unauthorized(new
                {
                    Message = "E-posta veya şifre hatalı."
                });
            }

            var result = await _signInManager
                .CheckPasswordSignInAsync(
                    user, dto.Password, true);

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    Message = "E-posta veya şifre hatalı ya da hesap geçici olarak kilitli."
                });
            }

            var principal = await _signInManager
                .CreateUserPrincipalAsync(user);

            return SignIn(
                principal,
                IdentityConstants.BearerScheme);
        }

        // Giriş yapan kullanıcının bilgileri
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> Me()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new
            {
                user.Id,
                user.Email,
                Roles = roles
            });
        }
    }
}
