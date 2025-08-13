using Application_RH_Web.Data;
using Application_RH_Web.Dtos;
using Application_RH_Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class DepartementController : ControllerBase
{
    private readonly AppDbContext _context;

    public DepartementController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<DepartementReadDto>>> GetAll()
    {
        var departements = await _context.Departements
            .Select(d => new DepartementReadDto
            {
                Id = d.Id,
                Nom = d.Nom,
                ManagerId = d.ManagerId
            })
            .ToListAsync();

        return Ok(departements);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartementReadDto>> GetById(int id)
    {
        var d = await _context.Departements.FindAsync(id);
        if (d == null) return NotFound("Département introuvable");

        return Ok(new DepartementReadDto
        {
            Id = d.Id,
            Nom = d.Nom,
            ManagerId = d.ManagerId
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartementReadDto>> Create(DepartementCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // 🔍 Vérifier que le manager existe
        var manager = await _context.Managers.FindAsync(dto.ManagerId);
        if (manager == null)
            return BadRequest("Le manager spécifié n'existe pas");

        // 🔍 Vérifier qu'il n'est pas déjà manager d'un autre département
        var managerAlreadyAssigned = await _context.Departements
            .AnyAsync(dep => dep.ManagerId == dto.ManagerId);
        if (managerAlreadyAssigned)
            return BadRequest("Ce manager est déjà assigné à un autre département");

        var departement = new Departement
        {
            Nom = dto.Nom,
            ManagerId = dto.ManagerId
        };

        _context.Departements.Add(departement);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = departement.Id },
            new DepartementReadDto
            {
                Id = departement.Id,
                Nom = departement.Nom,
                ManagerId = departement.ManagerId
            });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, DepartementUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var departement = await _context.Departements.FindAsync(id);
        if (departement == null)
            return NotFound("Département introuvable");

        // 🔍 Vérifier que le manager existe
        var manager = await _context.Managers.FindAsync(dto.ManagerId);
        if (manager == null)
            return BadRequest("Le manager spécifié n'existe pas");

        // 🔍 Vérifier qu'il n'est pas déjà manager d'un autre département
        var managerAlreadyAssigned = await _context.Departements
            .AnyAsync(dep => dep.ManagerId == dto.ManagerId && dep.Id != id);
        if (managerAlreadyAssigned)
            return BadRequest("Ce manager est déjà assigné à un autre département");

        departement.Nom = dto.Nom;
        departement.ManagerId = dto.ManagerId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var departement = await _context.Departements.FindAsync(id);
        if (departement == null)
            return NotFound("Département introuvable");

        _context.Departements.Remove(departement);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
