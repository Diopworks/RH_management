namespace Application_RH_Web.Dtos
{
    public class EmployeReadDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }          
        public string Password { get; set; }       
        public string Poste { get; set; }
        public DateTime DateEmbauche { get; set; }
        public decimal Salaire { get; set; }
        public int DepartementId { get; set; }
        public int? ManagerId { get; set; }
    }

    public class EmployeCreateDto
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Poste { get; set; }

        public string Email { get; set; }     // ✅ ajouté
        public string Password { get; set; }  // ✅ ajouté
        public DateTime DateEmbauche { get; set; }
        public decimal Salaire { get; set; }
        public int DepartementId { get; set; }
        public int? ManagerId { get; set; }
    }

    public class EmployeUpdateDto
    {
        public string Poste { get; set; }
        public decimal Salaire { get; set; }
        public int DepartementId { get; set; }

        public int? ManagerId { get; set; }
    }
}
