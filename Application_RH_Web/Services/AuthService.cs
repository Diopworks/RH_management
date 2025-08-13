using Application_RH_Web.Models;
using Application_RH_Web.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Application_RH_Web.Dtos;

namespace Application_RH_Web.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<string> Register(RegisterDto dto)
        {
            if (await _context.Utilisateurs.AnyAsync(u => u.Email == dto.Email))
                return "Email déjà utilisé";

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            Utilisateur user;

            // Choisir la bonne classe selon le rôle
            switch (dto.Role)
            {
                case Role.Admin:
                    user = new Admin
                    {
                        Nom = dto.Nom,
                        Prenom = dto.Prenom,
                        Email = dto.Email,
                        PasswordHash = passwordHash,
                        Role = dto.Role
                    };
                    _context.Admins.Add((Admin)user);
                    break;

                case Role.Manager:
                    user = new Manager
                    {
                        Nom = dto.Nom,
                        Prenom = dto.Prenom,
                        Email = dto.Email,
                        PasswordHash = passwordHash,
                        Role = dto.Role
                    };
                    _context.Managers.Add((Manager)user);
                    break;

                case Role.Employe:
                    user = new Employe
                    {
                        Nom = dto.Nom,
                        Prenom = dto.Prenom,
                        Email = dto.Email,
                        PasswordHash = passwordHash,
                        Role = dto.Role
                    };
                    _context.Employes.Add((Employe)user);
                    break;

                default:
                    // Par sécurité, on ne devrait jamais passer ici
                    return "Rôle non reconnu";
            }

            await _context.SaveChangesAsync();
            return "Inscription réussie";
        }

        public async Task<string> Login(LoginDto dto)
        {
            var user = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return "Email ou mot de passe incorrect";

            return GenerateJwtToken(user);
        }

        private string GenerateJwtToken(Utilisateur user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
