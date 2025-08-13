namespace Application_RH_Web.Dtos
{
    public class ManagerReadDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public int DepartementId { get; set; }
    }

    public class ManagerCreateDto
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int DepartementId { get; set; }
    }

    public class ManagerUpdateDto
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public int DepartementId { get; set; }
    }
}
