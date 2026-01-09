namespace GestionInscription.Models
{
    public class Inscription
    {
        public int Id { get; set; } // Clé primaire simple
        public DateTime Date { get; set; }
        public decimal Montant { get; set; }
        
        // Propriétés de navigation
        public Etudiant Etudiant { get; set; } = new Etudiant();
        public Classe Classe { get; set; } = new Classe();
        public AnneeScolaire AnneeScolaire { get; set; } = new AnneeScolaire();

        // Clés étrangères
        public string EtudiantMatricule { get; set; } = string.Empty;
        public string ClasseCode { get; set; } = string.Empty;
        public string AnneeScolaireCode { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Date:dd/MM/yyyy} - {Etudiant.Nom} {Etudiant.Prenom} - {Classe.Libelle} - {AnneeScolaire.Libelle} - {Montant} FCFA";
        }
    }
}