using Microsoft.EntityFrameworkCore;
using Application_RH_Web.Models;
namespace Application_RH_Web.Data

{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
        }

        public DbSet<Utilisateur> Utilisateurs { get; set; }


        public DbSet<Admin> Admins { get; set; }
        public DbSet<Departement> Departements { get; set; }

        public DbSet<Employe> Employes { get; set; }

        public DbSet<Manager> Managers { get; set; }


        public DbSet<Tache> Taches { get; set; }
     protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // Définition TPT : chaque type hérité a sa propre table
    modelBuilder.Entity<Utilisateur>().ToTable("Utilisateurs");
    modelBuilder.Entity<Admin>().ToTable("Admins");
    modelBuilder.Entity<Manager>().ToTable("Managers");
    modelBuilder.Entity<Employe>().ToTable("Employes");

    // Manager ↔ Département (1-1)
    modelBuilder.Entity<Departement>()
        .HasOne(d => d.Manager)
        .WithOne(m => m.Departement)
        .HasForeignKey<Departement>(d => d.ManagerId);

    // Département ↔ Employés (1-N)
    modelBuilder.Entity<Departement>()
        .HasMany(d => d.Employes)
        .WithOne(e => e.Departement)
        .HasForeignKey(e => e.DepartementId);

    // Manager ↔ Employés (1-N)
    modelBuilder.Entity<Manager>()
        .HasMany(m => m.Employes)
        .WithOne(e => e.Manager)
        .HasForeignKey(e => e.ManagerId);

    // Tâche ↔ Employé (N-1)
    modelBuilder.Entity<Tache>()
        .HasOne(t => t.Employe)
        .WithMany(e => e.Taches)      
        .HasForeignKey(t => t.EmployeId);

}



    }


}
