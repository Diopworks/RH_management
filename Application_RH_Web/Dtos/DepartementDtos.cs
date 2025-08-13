namespace Application_RH_Web.Dtos
{
    public class DepartementReadDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public int ManagerId { get; set; }

    }

    public class DepartementCreateDto
    {
        public string Nom { get; set; }
        public int ManagerId { get; set; }
    }

    public class DepartementUpdateDto
    {
        public string Nom { get; set; }
        public int ManagerId { get; set; }
    }
}
