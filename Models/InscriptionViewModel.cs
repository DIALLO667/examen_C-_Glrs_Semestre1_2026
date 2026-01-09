using System.ComponentModel.DataAnnotations;
using GestionInscription.Models;

namespace GestionInscription.Models // ou GestionInscription.ViewModels
{
    public class InscriptionViewModel
    {
        [Required(ErrorMessage = "Le matricule est requis")]
        [Display(Name = "Matricule")]
        public string Matricule { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est requis")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "La classe est requise")]
        [Display(Name = "Classe")]
        public string CodeClasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'année scolaire est requise")]
        [Display(Name = "Année Scolaire")]
        public string CodeAnneeScolaire { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le montant est requis")]
        [Range(1, double.MaxValue, ErrorMessage = "Le montant doit être positif")]
        [Display(Name = "Montant")]
        public decimal Montant { get; set; }

        [Display(Name = "Date d'inscription")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Now;

        // Pour les listes déroulantes
        public List<Classe> Classes { get; set; } = new List<Classe>();
        public List<AnneeScolaire> AnneesScolaires { get; set; } = new List<AnneeScolaire>();
        public List<Etudiant> EtudiantsExistants { get; set; } = new List<Etudiant>();
    }
}