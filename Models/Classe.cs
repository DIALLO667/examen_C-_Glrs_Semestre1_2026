using System.Collections.Generic;

namespace GestionInscription.Models
{
    public class Classe
    {
        public string Code { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public List<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        public override string ToString()
        {
            return $"{Code} - {Libelle}";
        }
    }
}