using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetAutoEcoleS4.Models
{
    internal class Moniteur
    {
        public string id_Moniteur { get; set; }//Clé primaire
        public string nom { get; set; }
        public string prenom { get; set; } //Auto ou manuelle
        public string permis_moniteur { get; set; }
        public int salaire_Moniteur {  get; set; }
        public Moniteur(string id_moniteur)
        {
            id_Moniteur = id_moniteur;
            nom = "";
            prenom = "";
            permis_moniteur = "";
            salaire_Moniteur = 0;
        }
        public Moniteur()
        {
            id_Moniteur = "";
            nom = "";
            prenom = "";
            permis_moniteur = "";
            salaire_Moniteur = 0;
        }
    }
}
