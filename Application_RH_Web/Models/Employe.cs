using System;

namespace Application_RH_Web.Models
{
    public class Employe:Utilisateur
    {
      public string Poste { get; set; }
    public DateTime DateEmbauche { get; set; }
    public decimal Salaire { get; set; }
     
    
    // Relation vers le département

    public int DepartementId { get; set; }
    public Departement Departement { get; set; }

    // Tâches assignées à l'employé
    public ICollection<Tache> Taches { get; set; }

    }
}
