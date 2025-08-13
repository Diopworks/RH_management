namespace Application_RH_Web.Models
{
    public class Tache
    {
        public int Id { get; set; }  // Propriété Id en majuscule (convention C#)

        public string Titre { get; set; } = string.Empty;  // initialisation pour éviter null

        public string Description { get; set; } = string.Empty;

        public DateTime DateDebut { get; set; }

        public DateTime DateFin { get; set; }

        public EtatTache Etat { get; set; }  // enum, pas "enum etat", il faut définir l'enum à part

        // Clé étrangère vers Employé
        public int EmployeId { get; set; }

        // Navigation vers Employé (doit être nullable si possible)
        public Employe Employe { get; set; }

        public int DepartementId { get; set; }

        public Departement Departement { get; set; }

    }
}
