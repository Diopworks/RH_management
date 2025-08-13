using Application_RH_Web.Data;
using Application_RH_Web.Dtos;
using Application_RH_Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class ManagerController : ControllerBase
{
    private readonly AppDbContext _context;

    public ManagerController(AppDbContext context)
    {
        _context = context;
    }

    // ✅ Création d'un manager - 1 seul manager par département
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeReadDto>> CreateManager(EmployeCreateDto dto)
    {
        // Vérifier qu'il n'y a pas déjà un manager dans ce département
        bool alreadyHasManager = await _context.Employes
            .AnyAsync(e => e.Poste == "Manager" && e.DepartementId == dto.DepartementId);

        if (alreadyHasManager)
            return BadRequest("Ce département a déjà un manager.");

        var manager = new Employe
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Poste = "Manager",
            DateEmbauche = dto.DateEmbauche,
            Salaire = dto.Salaire,
            DepartementId = dto.DepartementId
        };

        _context.Employes.Add(manager);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = manager.Id }, new EmployeReadDto
        {
            Id = manager.Id,
            Nom = manager.Nom,
            Prenom = manager.Prenom,
            Email = manager.Email,
            Poste = manager.Poste,
            DateEmbauche = manager.DateEmbauche,
            Salaire = manager.Salaire,
            DepartementId = manager.DepartementId
        });
    }

    // ✅ Récupérer les infos d'un manager (Admin ou lui-même)
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<EmployeReadDto>> GetById(int id)
    {
        var manager = await _context.Employes.FirstOrDefaultAsync(e => e.Id == id && e.Poste == "Manager");
        if (manager == null) return NotFound();

        // Si l'utilisateur connecté est Manager, il ne peut voir que ses infos
        if (User.IsInRole("Manager") && User.FindFirst(ClaimTypes.NameIdentifier)?.Value != manager.Id.ToString())
            return Unauthorized("Accès refusé");

        return Ok(new EmployeReadDto
        {
            Id = manager.Id,
            Nom = manager.Nom,
            Prenom = manager.Prenom,
            Email = manager.Email,
            Poste = manager.Poste,
            DateEmbauche = manager.DateEmbauche,
            Salaire = manager.Salaire,
            DepartementId = manager.DepartementId
        });
    }

    // ✅ Voir les employés de SON département
    [HttpGet("mes-employes")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<EmployeReadDto>>> GetMyEmployees()
    {
        var managerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var manager = await _context.Employes.FindAsync(managerId);
        if (manager == null || manager.Poste != "Manager")
            return Unauthorized("Accès refusé");

        var employes = await _context.Employes
            .Where(e => e.DepartementId == manager.DepartementId && e.Id != manager.Id)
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

    // ✅ Voir les tâches de SON département
    [HttpGet("mes-taches")]
    [Authorize(Roles = "Manager,Admin")]
    public async Task<ActionResult<IEnumerable<TacheReadDto>>> GetMyTasks()
    {
        var managerId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        var manager = await _context.Employes.FindAsync(managerId);
        if (manager == null || manager.Poste != "Manager")
            return Unauthorized("Accès refusé");

        var taches = await _context.Taches
            .Where(t => t.DepartementId == manager.DepartementId)
            .Select(t => new TacheReadDto
            {
                Id = t.Id,
                Titre = t.Titre,
                Description = t.Description,
                DateDebut = t.DateDebut,
                DateFin = t.DateFin,
                Etat = t.Etat.ToString(), // conversion explicite
                DepartementId = t.DepartementId
            })
            .ToListAsync();

        return Ok(taches);
    }

    // ✅ Supprimer un manager (Admin uniquement)
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteManager(int id)
    {
        var manager = await _context.Employes.FirstOrDefaultAsync(e => e.Id == id && e.Poste == "Manager");
        if (manager == null) return NotFound();

        // Vérifier si le manager a encore des employés
        bool hasEmployees = await _context.Employes.AnyAsync(e => e.ManagerId == id);
        if (hasEmployees)
            return BadRequest("Impossible de supprimer ce manager : il supervise encore des employés.");

        _context.Employes.Remove(manager);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
