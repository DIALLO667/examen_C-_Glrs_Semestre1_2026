using GestionInscription.Models;

namespace GestionInscription.Services.Interfaces
{
    public interface IInscriptionService
    {
        Task CreerInscriptionAsync(Inscription inscription);
        Task<List<Inscription>> ListerToutesInscriptionsAsync();
        Task<List<Inscription>> ListerInscriptionsEtudiantAsync(string matricule);
        Task<List<Classe>> GetClassesAsync();
        Task<List<AnneeScolaire>> GetAnneesScolairesAsync();
        Task<List<Etudiant>> GetEtudiantsAsync();
        Task<Etudiant?> GetEtudiantAsync(string matricule);
        Task<AnneeScolaire?> GetAnneeEncoursAsync();
        Etudiant CreerEtudiant(string matricule, string nom, string prenom);
    }
}