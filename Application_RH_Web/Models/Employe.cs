namespace Application_RH_Web.Models
{
    public class Employe:Utilisateur
    {
   
        public string Poste { get; set; }   
        public decimal Salaire { get; set; }
        public DateTime DateEmbauche { get; set; }


        // FK vers le département
        public int DepartementId { get; set; }
        public Departement Departement { get; set; }

        // FK vers le manager
        public int? ManagerId { get; set; }
        public Manager Manager { get; set; }

        
        public ICollection<Tache> Taches { get; set; }
    }
}
