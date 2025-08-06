using Microsoft.EntityFrameworkCore;
using Application_RH_Web.Models;
namespace Application_RH_Web.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
        }

        public DbSet<Utilisateur> Utilisateurs { get; set; }
        public DbSet <Employe> Employes { get; set; }

        public DbSet<Departement> Departements { get; set; }

        public  DbSet <Tache> Taches { get; set; }

      


    }
}
