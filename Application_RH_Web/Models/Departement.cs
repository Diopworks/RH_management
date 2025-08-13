namespace Application_RH_Web.Models
{
    public class Departement
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;

        // Relation 1-1 : Un manager gère un seul département
        public int ManagerId { get; set; }
        public Manager Manager { get; set; }

        // Relation 1-N : Un département a plusieurs employés
        public ICollection<Employe> Employes { get; set; }
    }
}
