namespace Application_RH_Web.Dtos
{
    public class TacheReadDto
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string Etat { get; set; }
        public int EmployeId { get; set; }

        public int DepartementId { get; set; }
    }

    public class TacheCreateDto
    {
        public string Titre { get; set; }
        public string Description { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string Etat { get; set; }
        public int EmployeId { get; set; }
    }

    public class TacheUpdateDto
    {
        public string Titre { get; set; }
        public string Description { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public string Etat { get; set; }


    }
}
