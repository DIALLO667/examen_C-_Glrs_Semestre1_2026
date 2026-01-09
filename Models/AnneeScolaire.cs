using System.Collections.Generic;

namespace GestionInscription.Models
{
    public enum StatutAnnee
    {
        Encours,
        Cloturee
    }

    public class AnneeScolaire
    {
        public string Code { get; set; } = string.Empty;
        public string Libelle { get; set; } = string.Empty;
        public StatutAnnee Statut { get; set; }
        public List<Inscription> Inscriptions { get; set; } = new List<Inscription>();

        public override string ToString()
        {
            return $"{Code} - {Libelle} ({Statut})";
        }
    }
}