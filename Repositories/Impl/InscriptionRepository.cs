using Microsoft.EntityFrameworkCore;
using GestionInscription.Data;
using GestionInscription.Models;
using GestionInscription.Repositories.Interfaces;

namespace GestionInscription.Repositories.Impl
{
    public class InscriptionRepository : IInscriptionRepository
    {
        private readonly AppDbContext _context;

        public InscriptionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddInscriptionAsync(Inscription inscription)
        {
            await _context.Inscriptions.AddAsync(inscription);
        }

        public async Task<List<Inscription>> GetAllInscriptionsAsync()
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .ToListAsync();
        }

        public async Task<List<Inscription>> GetInscriptionsByEtudiantAsync(string matricule)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .Where(i => i.Etudiant.Matricule == matricule)
                .ToListAsync();
        }

        public async Task<List<Classe>> GetAllClassesAsync()
        {
            return await _context.Classes.ToListAsync();
        }

        public async Task<List<AnneeScolaire>> GetAllAnneesScolairesAsync()
        {
            return await _context.AnneesScolaires.ToListAsync();
        }

        public async Task<List<Etudiant>> GetAllEtudiantsAsync()
        {
            return await _context.Etudiants
                .Include(e => e.Inscriptions)
                .ToListAsync();
        }

        public async Task<Etudiant?> GetEtudiantByMatriculeAsync(string matricule)
        {
            return await _context.Etudiants
                .Include(e => e.Inscriptions)
                .FirstOrDefaultAsync(e => e.Matricule == matricule);
        }

        public async Task<AnneeScolaire?> GetAnneeScolaireEncoursAsync()
        {
            return await _context.AnneesScolaires
                .FirstOrDefaultAsync(a => a.Statut == StatutAnnee.Encours);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}