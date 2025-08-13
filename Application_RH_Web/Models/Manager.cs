namespace Application_RH_Web.Models
{
    public class Manager:Utilisateur

    {
        public int DepartementId { get; set; }
        // Le département qu’il gère(relation 1-1)
        public Departement Departement { get; set; }

        // Les employés qu’il supervise (relation 1-N)
        public ICollection<Employe> Employes { get; set; }

    }
}

