using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Basededonnee_Gestionclientcommandes.Models

{
    public class Commande
    {
        public int IdCommande { get; set; }
        public DateTime DateCommande { get; set; }
        public decimal Montant { get; set; }
        public string? Description { get; set; }
        public int IdClient { get; set; }
    }
}
