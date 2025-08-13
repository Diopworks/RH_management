using Application_RH_Web.Data;
using Application_RH_Web.Dtos;
using Application_RH_Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class TacheController : ControllerBase
{
    private readonly AppDbContext _context;

    public TacheController(AppDbContext context)
    {
        _context = context;
    }

    // Méthode pour récupérer l'ID du manager connecté
    private int GetCurrentManagerId()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdString);
    }

    // Récupérer le département du manager connecté
    private async Task<Departement> GetManagerDepartement()
    {
        var managerId = GetCurrentManagerId();
        var departement = await _context.Departements
            .Include(d => d.Manager)
            .FirstOrDefaultAsync(d => d.Manager.Id == managerId);
        return departement;
    }

    // GET : api/Tache
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<IEnumerable<TacheReadDto>>> GetAll()
    {
        if (User.IsInRole("Admin"))
        {
            // Admin peut voir toutes les tâches
            var tachesAdmin = await _context.Taches
                .Include(t => t.Employe)
                .Select(t => new TacheReadDto
                {
                    Id = t.Id,
                    Titre = t.Titre,
                    Description = t.Description,
                    DateDebut = t.DateDebut,
                    DateFin = t.DateFin,
                    Etat = t.Etat.ToString(),
                    EmployeId = t.EmployeId
                })
                .ToListAsync();

            return Ok(tachesAdmin);
        }

        // Manager : on limite aux tâches du département du manager
        var departement = await GetManagerDepartement();
        if (departement == null)
            return Forbid("Vous ne gérez aucun département.");

        var taches = await _context.Taches
            .Include(t => t.Employe)
            .Where(t => t.Employe.DepartementId == departement.Id)
            .Select(t => new TacheReadDto
            {
                Id = t.Id,
                Titre = t.Titre,
                Description = t.Description,
                DateDebut = t.DateDebut,
                DateFin = t.DateFin,
                Etat = t.Etat.ToString(),
                EmployeId = t.EmployeId
            })
            .ToListAsync();

        return Ok(taches);
    }

    // POST : api/Tache
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> Create(TacheCreateDto dto)
    {
        // Valider dates
        if (dto.DateDebut >= dto.DateFin)
            return BadRequest("La date de début doit être antérieure à la date de fin.");

        // Valider état (conversion string => enum)
        if (!Enum.TryParse<EtatTache>(dto.Etat, true, out var etat))
            return BadRequest("État de tâche invalide.");

        // Vérifier que l'employé existe et est dans le département du manager (si rôle Manager)
        var employe = await _context.Employes.FindAsync(dto.EmployeId);
        if (employe == null)
            return BadRequest("Employé inexistant.");

        if (User.IsInRole("Manager"))
        {
            var departement = await GetManagerDepartement();
            if (departement == null)
                return Forbid("Vous ne gérez aucun département.");

            if (employe.DepartementId != departement.Id)
                return BadRequest("L'employé ne fait pas partie de votre département.");
        }

        var tache = new Tache
        {
            Titre = dto.Titre,
            Description = dto.Description,
            DateDebut = dto.DateDebut,
            DateFin = dto.DateFin,
            Etat = etat,
            EmployeId = dto.EmployeId
        };

        _context.Taches.Add(tache);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = tache.Id }, dto);
    }

    // GET : api/Tache/{id}
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<TacheReadDto>> GetById(int id)
    {
        var tache = await _context.Taches.Include(t => t.Employe).FirstOrDefaultAsync(t => t.Id == id);
        if (tache == null)
            return NotFound();

        if (User.IsInRole("Manager"))
        {
            var departement = await GetManagerDepartement();
            if (departement == null)
                return Forbid("Vous ne gérez aucun département.");

            if (tache.Employe.DepartementId != departement.Id)
                return Forbid("Cette tâche ne fait pas partie de votre département.");
        }

        return Ok(new TacheReadDto
        {
            Id = tache.Id,
            Titre = tache.Titre,
            Description = tache.Description,
            DateDebut = tache.DateDebut,
            DateFin = tache.DateFin,
            Etat = tache.Etat.ToString(),
            EmployeId = tache.EmployeId
        });
    }

    // PUT : api/Tache/{id}
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, TacheUpdateDto dto)
    {
        var tache = await _context.Taches.Include(t => t.Employe).FirstOrDefaultAsync(t => t.Id == id);
        if (tache == null)
            return NotFound();

        if (User.IsInRole("Manager"))
        {
            var departement = await GetManagerDepartement();
            if (departement == null)
                return Forbid("Vous ne gérez aucun département.");

            if (tache.Employe.DepartementId != departement.Id)
                return Forbid("Cette tâche ne fait pas partie de votre département.");

            // Vérifier que l'employé appartient bien au département
            var employe = await _context.Employes.FindAsync(dto.EmployeId);
            if (employe == null || employe.DepartementId != departement.Id)
                return BadRequest("L'employé ne fait pas partie de votre département.");
        }

        if (dto.DateDebut >= dto.DateFin)
            return BadRequest("La date de début doit être antérieure à la date de fin.");

        if (!Enum.TryParse<EtatTache>(dto.Etat, true, out var etat))
            return BadRequest("État de tâche invalide.");

        tache.Titre = dto.Titre;
        tache.Description = dto.Description;
        tache.DateDebut = dto.DateDebut;
        tache.DateFin = dto.DateFin;
        tache.Etat = etat;
        tache.EmployeId = dto.EmployeId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE : api/Tache/{id}
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var tache = await _context.Taches.Include(t => t.Employe).FirstOrDefaultAsync(t => t.Id == id);
        if (tache == null)
            return NotFound();

        if (User.IsInRole("Manager"))
        {
            var departement = await GetManagerDepartement();
            if (departement == null)
                return Forbid("Vous ne gérez aucun département.");

            if (tache.Employe.DepartementId != departement.Id)
                return Forbid("Cette tâche ne fait pas partie de votre département.");
        }

        _context.Taches.Remove(tache);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
