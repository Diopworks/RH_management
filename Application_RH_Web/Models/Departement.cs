namespace Application_RH_Web.Models
{
    public class Departement
    {
        public int id { get; set; }
        
        public string nom_departement { get; set; }

        // Responsable du département (User avec rôle MANAGER)
        public int ManagerId { get; set; }
        public Utilisateur Manager { get; set; }

 
        public ICollection<Employe> Employes { get; set; }

    }
}
