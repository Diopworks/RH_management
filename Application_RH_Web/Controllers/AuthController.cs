using Application_RH_Web.Dtos;
using Application_RH_Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application_RH_Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        // ✅ Injection de dépendance
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Enregistrement d'un nouvel utilisateur (Admin uniquement)
        /// </summary>
        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.Register(dto);

            if (result == null)
                return BadRequest("Erreur lors de l'enregistrement");

            if (result == "Email déjà utilisé")
                return BadRequest(result);

            return Ok(new { token = result });
        }

        /// <summary>
        /// Connexion d'un utilisateur
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.Login(dto);

            if (result == null || result == "Email ou mot de passe incorrect")
                return Unauthorized("Email ou mot de passe incorrect");

            return Ok(new { token = result });
        }
    }
}
