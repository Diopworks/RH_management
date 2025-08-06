using System;

namespace Application_RH_Web.Models
{
    public class Tache
    {
        public int id { get; set; }
        public string titre { get; set; }
        public string description { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }

        public string etat { get; set; }
        public int EmployeId { get; set; }
        public Employe Employe { get; set; }
    }
}
