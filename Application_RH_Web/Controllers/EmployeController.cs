using Application_RH_Web.Data;
using Application_RH_Web.Dtos;
using Application_RH_Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class EmployeController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<IEnumerable<EmployeReadDto>>> GetAll()
    {
        var employes = await _context.Employes
            .Select(e => new EmployeReadDto
            {
                Id = e.Id,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                Poste = e.Poste,
                DateEmbauche = e.DateEmbauche,
                Salaire = e.Salaire,
                DepartementId = e.DepartementId,
                ManagerId = e.ManagerId
            })
            .ToListAsync();

        return Ok(employes);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Manager,Employe")]
    public async Task<ActionResult<EmployeReadDto>> GetById(int id)
    {
        var e = await _context.Employes.FindAsync(id);
        if (e == null) return NotFound("Employé introuvable");

        return Ok(new EmployeReadDto
        {
            Id = e.Id,
            Nom = e.Nom,
            Prenom = e.Prenom,
            Email = e.Email,
            Poste = e.Poste,
            DateEmbauche = e.DateEmbauche,
            Salaire = e.Salaire,
            DepartementId = e.DepartementId,
            ManagerId = e.ManagerId
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<EmployeReadDto>> Create(EmployeCreateDto dto)
    {
        // ✅ Vérifier si l'email existe déjà
        var emailExists = await _context.Employes.AnyAsync(e => e.Email == dto.Email);
        if (emailExists)
            return BadRequest("Cet email est déjà utilisé");

        // ✅ Vérifier si le département existe
        var departement = await _context.Departements.FindAsync(dto.DepartementId);
        if (departement == null)
            return BadRequest("Le département spécifié n'existe pas");

        // ✅ Vérifier si le manager existe (si ManagerId fourni)
        if (dto.ManagerId.HasValue)
        {
            var manager = await _context.Managers.FindAsync(dto.ManagerId.Value);
            if (manager == null)
                return BadRequest("Le manager spécifié n'existe pas");
        }

        var employe = new Employe
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            PasswordHash = string.IsNullOrWhiteSpace(dto.Password)
                ? null
                : BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Poste = dto.Poste,
            DateEmbauche = dto.DateEmbauche,
            Salaire = dto.Salaire,
            DepartementId = dto.DepartementId,
            ManagerId = dto.ManagerId
        };

        _context.Employes.Add(employe);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = employe.Id },
            new EmployeReadDto
            {
                Id = employe.Id,
                Nom = employe.Nom,
                Prenom = employe.Prenom,
                Email = employe.Email,
                Poste = employe.Poste,
                DateEmbauche = employe.DateEmbauche,
                Salaire = employe.Salaire,
                DepartementId = employe.DepartementId,
                ManagerId = employe.ManagerId
            });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, EmployeUpdateDto dto)
    {
        var employe = await _context.Employes.FindAsync(id);
        if (employe == null) return NotFound("Employé introuvable");

        // ✅ Vérifier le département
        var departement = await _context.Departements.FindAsync(dto.DepartementId);
        if (departement == null)
            return BadRequest("Le département spécifié n'existe pas");

        // ✅ Vérifier le manager (si fourni)
        if (dto.ManagerId.HasValue)
        {
            var manager = await _context.Managers.FindAsync(dto.ManagerId.Value);
            if (manager == null)
                return BadRequest("Le manager spécifié n'existe pas");
        }

        employe.Poste = dto.Poste;
        employe.Salaire = dto.Salaire;
        employe.DepartementId = dto.DepartementId;
        employe.ManagerId = dto.ManagerId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var employe = await _context.Employes.FindAsync(id);
        if (employe == null) return NotFound("Employé introuvable");

        _context.Employes.Remove(employe);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
