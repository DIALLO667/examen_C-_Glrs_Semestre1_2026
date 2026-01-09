using Microsoft.EntityFrameworkCore;
using GestionInscription.Models;

namespace GestionInscription.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<AnneeScolaire> AnneesScolaires { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration Etudiant
            modelBuilder.Entity<Etudiant>()
                .HasKey(e => e.Matricule);
            
            modelBuilder.Entity<Etudiant>()
                .HasMany(e => e.Inscriptions)
                .WithOne(i => i.Etudiant)
                .HasForeignKey(i => i.EtudiantMatricule)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuration Classe
            modelBuilder.Entity<Classe>()
                .HasKey(c => c.Code);
            
            modelBuilder.Entity<Classe>()
                .HasMany(c => c.Inscriptions)
                .WithOne(i => i.Classe)
                .HasForeignKey(i => i.ClasseCode)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuration AnneeScolaire
            modelBuilder.Entity<AnneeScolaire>()
                .HasKey(a => a.Code);
            
            modelBuilder.Entity<AnneeScolaire>()
                .HasMany(a => a.Inscriptions)
                .WithOne(i => i.AnneeScolaire)
                .HasForeignKey(i => i.AnneeScolaireCode)
                .OnDelete(DeleteBehavior.Restrict);

            // Données initiales
            modelBuilder.Entity<Classe>().HasData(
                new Classe { Code = "CP1", Libelle = "Classe Préparatoire 1" },
                new Classe { Code = "CP2", Libelle = "Classe Préparatoire 2" },
                new Classe { Code = "G1", Libelle = "Génie Informatique 1" },
                new Classe { Code = "G2", Libelle = "Génie Informatique 2" },
                new Classe { Code = "G3", Libelle = "Génie Informatique 3" }
            );

            modelBuilder.Entity<AnneeScolaire>().HasData(
                new AnneeScolaire 
                { 
                    Code = "2023-2024", 
                    Libelle = "Année scolaire 2023-2024", 
                    Statut = StatutAnnee.Encours 
                },
                new AnneeScolaire 
                { 
                    Code = "2024-2025", 
                    Libelle = "Année scolaire 2024-2025", 
                    Statut = StatutAnnee.Encours 
                }
            );

            // Étudiants d'exemple
            modelBuilder.Entity<Etudiant>().HasData(
                new Etudiant { Matricule = "ET001", Nom = "Dupont", Prenom = "Jean" },
                new Etudiant { Matricule = "ET002", Nom = "Martin", Prenom = "Marie" },
                new Etudiant { Matricule = "ET003", Nom = "Durand", Prenom = "Pierre" }
            );
        }
    }
}