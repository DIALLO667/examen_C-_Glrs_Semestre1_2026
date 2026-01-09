using GestionInscription.Models;
using GestionInscription.Repositories.Interfaces;
using GestionInscription.Services.Interfaces;

namespace GestionInscription.Services.Impl
{
    public class InscriptionService : IInscriptionService
    {
        private readonly IInscriptionRepository _inscriptionRepository;

        public InscriptionService(IInscriptionRepository inscriptionRepository)
        {
            _inscriptionRepository = inscriptionRepository;
        }

        public async Task CreerInscriptionAsync(Inscription inscription)
        {
            if (inscription.Montant <= 0)
                throw new ArgumentException("Le montant doit être positif");
            
            if (inscription.Etudiant == null)
                throw new ArgumentNullException(nameof(inscription.Etudiant));
            
            if (inscription.Classe == null)
                throw new ArgumentNullException(nameof(inscription.Classe));
            
            if (inscription.AnneeScolaire == null)
                throw new ArgumentNullException(nameof(inscription.AnneeScolaire));

            // Vérifier si l'étudiant existe déjà
            var etudiantExist = await _inscriptionRepository.GetEtudiantByMatriculeAsync(inscription.Etudiant.Matricule);
            
            await _inscriptionRepository.AddInscriptionAsync(inscription);
            await _inscriptionRepository.SaveChangesAsync();
        }

        public async Task<List<Inscription>> ListerToutesInscriptionsAsync()
        {
            return await _inscriptionRepository.GetAllInscriptionsAsync();
        }

        public async Task<List<Inscription>> ListerInscriptionsEtudiantAsync(string matricule)
        {
            if (string.IsNullOrWhiteSpace(matricule))
                throw new ArgumentException("Le matricule est requis");

            return await _inscriptionRepository.GetInscriptionsByEtudiantAsync(matricule);
        }

        public async Task<List<Classe>> GetClassesAsync()
        {
            return await _inscriptionRepository.GetAllClassesAsync();
        }

        public async Task<List<AnneeScolaire>> GetAnneesScolairesAsync()
        {
            return await _inscriptionRepository.GetAllAnneesScolairesAsync();
        }

        public async Task<List<Etudiant>> GetEtudiantsAsync()
        {
            return await _inscriptionRepository.GetAllEtudiantsAsync();
        }

        public async Task<Etudiant?> GetEtudiantAsync(string matricule)
        {
            return await _inscriptionRepository.GetEtudiantByMatriculeAsync(matricule);
        }

        public async Task<AnneeScolaire?> GetAnneeEncoursAsync()
        {
            return await _inscriptionRepository.GetAnneeScolaireEncoursAsync();
        }

        public Etudiant CreerEtudiant(string matricule, string nom, string prenom)
        {
            if (string.IsNullOrWhiteSpace(matricule))
                throw new ArgumentException("Le matricule est requis");
            
            if (string.IsNullOrWhiteSpace(nom))
                throw new ArgumentException("Le nom est requis");

            return new Etudiant
            {
                Matricule = matricule,
                Nom = nom,
                Prenom = prenom
            };
        }
    }
}