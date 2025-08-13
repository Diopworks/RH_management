namespace Application_RH_Web.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public Role Role { get; set; }


        public DateTime DateCreation { get; set; } = DateTime.UtcNow;

      

    }
}
