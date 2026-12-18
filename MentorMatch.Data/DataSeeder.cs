using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;

namespace MentorMatch.Data
{
    public class DataSeeder
    {
        private readonly MentorMatchDbContext _context;
        public DataSeeder(MentorMatchDbContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            // Seulement si la table est vide
            if (_context.EtudiantsMentors.Any())
            {
                return;
            }

            // ===========================
            // ÉTUDIANTS MENTORS
            // ===========================

            List<EtudiantMentor> mentors = new List<EtudiantMentor>
            {
                // Mentors avec demandes
                new EtudiantMentor
                {
                    Nom = "Tremblay",
                    Prenom = "Sophie",
                    Session = 5,
                    Specialite = TypeSpecialite.Programmation,
                    CompetencePrincipale = DomaineCompetence.AppWindows
                },
                new EtudiantMentor
                {
                    Nom = "Gagnon",
                    Prenom = "Marc",
                    Session = 4,
                    Specialite = TypeSpecialite.Programmation,
                    CompetencePrincipale = DomaineCompetence.BasesDeDonnees
                },
                new EtudiantMentor
                {
                    Nom = "Lavoie",
                    Prenom = "Emilie",
                    Session = 6,
                    Specialite = TypeSpecialite.Réseau,
                    CompetencePrincipale = DomaineCompetence.SecuriteClientServeur
                },

                // Mentors sans demandes
                new EtudiantMentor
                {
                    Nom = "Roy",
                    Prenom = "Thomas",
                    Session = 2,
                    Specialite = TypeSpecialite.Programmation,
                    CompetencePrincipale = DomaineCompetence.LogiqueProg
                },
                new EtudiantMentor
                {
                    Nom = "Côté",
                    Prenom = "Julie",
                    Session = 3,
                    Specialite = TypeSpecialite.Programmation,
                    CompetencePrincipale = DomaineCompetence.OrienteeObjet
                },
                new EtudiantMentor
                {
                    Nom = "Boucher",
                    Prenom = "Alex",
                    Session = 5,
                    Specialite = TypeSpecialite.Programmation,
                    CompetencePrincipale = DomaineCompetence.InterfacesWeb
                },
                new EtudiantMentor
                {
                    Nom = "Bergeron",
                    Prenom = "Mathieu",
                    Session = 4,
                    Specialite = TypeSpecialite.Réseau,
                    CompetencePrincipale = DomaineCompetence.ProgClientServeur
                }
            };

            _context.EtudiantsMentors.AddRange(mentors);
            _context.SaveChanges();

            // ===========================
            // DEMANDES DE MENTORAT
            // ===========================

            DateOnly dateAujourdhui = DateOnly.FromDateTime(DateTime.Now);

            List<DemandeMentorat> demandes = new List<DemandeMentorat>
            {
                // ========================================
                // DEMANDES EN ATTENTE (actives sans mentor)
                // ========================================

                new DemandeMentorat
                {
                    Titre = "Besoin d'aide en programmation orientée objet",
                    Description = "LINQ et les expressions lambda me donnent du fil à retordre. J'ai besoin d'explications claires.",
                    NumeroEtudiant = "2234567",
                    Domaine = DomaineCompetence.OrienteeObjet,
                    DateFin = dateAujourdhui.AddDays(14),
                    EtudiantMentorId = null
                },
                new DemandeMentorat
                {
                    Titre = "Révision logique de programmation",
                    Description = "Je dois réviser les boucles et les conditions pour mon examen la semaine prochaine.",
                    NumeroEtudiant = "1647892",
                    Domaine = DomaineCompetence.LogiqueProg,
                    DateFin = dateAujourdhui.AddDays(6),
                    EtudiantMentorId = null
                },
                new DemandeMentorat
                {
                    Titre = "Aide avec HTML/CSS et JavaScript",
                    Description = "Mon site web ne s'affiche pas correctement sur mobile. Besoin d'aide avec le responsive design.",
                    NumeroEtudiant = "1543821",
                    Domaine = DomaineCompetence.InterfacesWeb,
                    DateFin = dateAujourdhui.AddDays(10),
                    EtudiantMentorId = null
                },
                new DemandeMentorat
                {
                    Titre = "Stress et anxiété avant les examens",
                    Description = "J'ai besoin de soutien moral et de conseils pour gérer mon stress pendant la période d'examens.",
                    NumeroEtudiant = "5478267",
                    Domaine = DomaineCompetence.SoutienMoral,
                    DateFin = dateAujourdhui.AddDays(5),
                    EtudiantMentorId = null
                },
                new DemandeMentorat
                {
                    Titre = "Conception de base de données relationnelle",
                    Description = "J'ai besoin d'aide pour modéliser correctement ma base de données pour mon projet final.",
                    NumeroEtudiant = "2864569",
                    Domaine = DomaineCompetence.Conception,
                    DateFin = dateAujourdhui.AddDays(9),
                    EtudiantMentorId = null
                },
                new DemandeMentorat
                {
                    Titre = "Préparation ASP.NET Core",
                    Description = "Aide pour comprendre les bases d'ASP.NET avant mon projet de session.",
                    NumeroEtudiant = "2234567",
                    Domaine = DomaineCompetence.WEBenASPNET,
                    DateFin = dateAujourdhui.AddDays(21),
                    EtudiantMentorId = null
                },
                new DemandeMentorat
                {
                    Titre = "Introduction aux applications mobiles",
                    Description = "Je veux apprendre les bases des apps mobiles avant le début du cours.",
                    NumeroEtudiant = "2234569",
                    Domaine = DomaineCompetence.AppMobiles,
                    DateFin = dateAujourdhui.AddDays(30),
                    EtudiantMentorId = null
                },


                // ========================================
                // DEMANDES TERMINÉES (date fin dépassée)
                // ========================================

                // TODO: Une demande terminée sans mentor
                new DemandeMentorat
                {
                    Titre = "Besoin d'aide pour la sécurité client-serveur",
                    Description = "Je n'ai pas réussi à sécuriser mon application web. Besoin d'aide pour comprendre les concepts.",
                    NumeroEtudiant = "2234568",
                    Domaine = DomaineCompetence.SecuriteClientServeur,
                    DateFin = dateAujourdhui.AddDays(-5),
                    EtudiantMentorId = null
                },
                // TODO: Ajouter une demande terminée avec mentor (ex.: complétée par Marc)
                new DemandeMentorat
                {
                    Titre = "Révision des bases de données",
                    Description = "J'ai besoin d'aide pour comprendre les relations entre les tables et les clés étrangères.",
                    NumeroEtudiant = "2234570",
                    Domaine = DomaineCompetence.BasesDeDonnees,
                    DateFin = dateAujourdhui.AddDays(-3),
                    EtudiantMentorId = mentors.FirstOrDefault(m => m.Nom == "Gagnon" && m.Prenom == "Marc")?.Id
                },

                // ========================================
                // DEMANDES EN COURS (actives avec mentor assigné)
                // ========================================

                // TODO: Créer 2 demandes en cours avec le même mentor assigné (ex.: assignées à Sophie)
                   new DemandeMentorat
                   {
                          Titre = "Aide pour le projet final en programmation",
                          Description = "Je suis bloqué sur une fonctionnalité de mon projet et j'ai besoin de conseils pour avancer.",
                          NumeroEtudiant = "2234571",
                          Domaine = DomaineCompetence.AppWindows,
                          DateFin = dateAujourdhui.AddDays(7),
                          EtudiantMentorId = mentors.FirstOrDefault(m => m.Nom == "Tremblay" && m.Prenom == "Sophie")?.Id
                   },
                   new DemandeMentorat
                     {
                              Titre = "Révision des concepts de programmation",
                              Description = "J'ai besoin d'aide pour réviser les concepts de programmation avant mon examen.",
                              NumeroEtudiant = "2234572",
                              Domaine = DomaineCompetence.AppWindows,
                              DateFin = dateAujourdhui.AddDays(7),
                              EtudiantMentorId = mentors.FirstOrDefault(m => m.Nom == "Tremblay" && m.Prenom == "Sophie")?.Id
                     },
                   
                // TODO: Créer 2 autres demandes en cours avec différents mentor assignés

                     new DemandeMentorat
                     {
                          Titre = "Aide pour la sécurité client-serveur",
                          Description = "Je n'arrive pas à sécuriser mon application web. Besoin d'aide pour comprendre les concepts.",
                          NumeroEtudiant = "2234573",
                          Domaine = DomaineCompetence.SecuriteClientServeur,
                          DateFin = dateAujourdhui,
                          EtudiantMentorId = mentors.FirstOrDefault(m => m.Nom == "Lavoie" && m.Prenom == "Emilie")?.Id
                     },
                     new DemandeMentorat
                     {
                          Titre = "Révision des bases de données",
                          Description = "J'ai besoin d'aide pour comprendre les relations entre les tables et les clés étrangères.",
                          NumeroEtudiant = "2234574",
                          Domaine = DomaineCompetence.BasesDeDonnees,
                          DateFin = dateAujourdhui.AddDays(5),
                          EtudiantMentorId = mentors.FirstOrDefault(m => m.Nom == "Gagnon" && m.Prenom == "Marc")?.Id
                     }


            };

            _context.DemandesMentorat.AddRange(demandes);
            _context.SaveChanges();

        }
    }
}
