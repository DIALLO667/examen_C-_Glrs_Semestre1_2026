using GestionInscription.Models;

namespace GestionInscription.Repositories.Interfaces
{
    public interface IInscriptionRepository
    {
        Task AddInscriptionAsync(Inscription inscription);
        Task<List<Inscription>> GetAllInscriptionsAsync();
        Task<List<Inscription>> GetInscriptionsByEtudiantAsync(string matricule);
        Task<List<Classe>> GetAllClassesAsync();
        Task<List<AnneeScolaire>> GetAllAnneesScolairesAsync();
        Task<List<Etudiant>> GetAllEtudiantsAsync();
        Task<Etudiant?> GetEtudiantByMatriculeAsync(string matricule);
        Task<AnneeScolaire?> GetAnneeScolaireEncoursAsync();
        Task<bool> SaveChangesAsync();
    }
}