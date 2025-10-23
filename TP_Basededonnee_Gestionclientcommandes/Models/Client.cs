using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Basededonnee_Gestionclientcommande.Models
{
    public class Client
    {
        public int IdClient { get; set; }
        public string Nom { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Telephone { get; set; }
    }
}