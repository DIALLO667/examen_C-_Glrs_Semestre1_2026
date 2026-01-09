using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionInscription.Data;
using GestionInscription.Models;

namespace GestionInscription.Controllers
{
    public class InscriptionController : Controller
    {
        private readonly AppDbContext _context;

        public InscriptionController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Inscription
        public async Task<IActionResult> Index()
        {
            var inscriptions = await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Classe)
                .Include(i => i.AnneeScolaire)
                .OrderByDescending(i => i.Date)
                .ToListAsync();
            
            return View(inscriptions);
        }

        // GET: /Inscription/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Classes = await _context.Classes.OrderBy(c => c.Libelle).ToListAsync();
            ViewBag.AnneesScolaires = await _context.AnneesScolaires.OrderByDescending(a => a.Code).ToListAsync();
            ViewBag.Etudiants = await _context.Etudiants.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToListAsync();
            
            return View();
        }

        // POST: /Inscription/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection form)
        {
            try
            {
                var inscription = new Inscription
                {
                    Date = DateTime.Parse(form["Date"]),
                    Montant = decimal.Parse(form["Montant"]),
                    EtudiantMatricule = form["Matricule"],
                    ClasseCode = form["CodeClasse"],
                    AnneeScolaireCode = form["CodeAnneeScolaire"]
                };

                _context.Inscriptions.Add(inscription);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Inscription créée avec succès!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Erreur: {ex.Message}";
                ViewBag.Classes = await _context.Classes.OrderBy(c => c.Libelle).ToListAsync();
                ViewBag.AnneesScolaires = await _context.AnneesScolaires.OrderByDescending(a => a.Code).ToListAsync();
                ViewBag.Etudiants = await _context.Etudiants.OrderBy(e => e.Nom).ThenBy(e => e.Prenom).ToListAsync();
                
                return View();
            }
        }
    }
}