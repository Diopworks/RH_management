namespace Application_RH_Web.Models
{
    public class Utilisateur
    {
        public int id  {get; set;}
     public string nom { get; set; }
        public string prenom { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string role { get; set; }

    }
}
