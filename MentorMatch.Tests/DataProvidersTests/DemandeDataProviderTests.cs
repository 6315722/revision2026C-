using MentorMatch.Data;
using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Tests.DataProvidersTests
{
    public class DemandeDataProviderTests
    {
        /// <summary>
        /// Permet de créer un DemandeDataProvider avec un contexte de
        /// base de données en mémoire pour les tests.
        /// </summary>
        /// <param name="context">Le contexte de base de données en mémoire.</param>
        /// <returns>Le fournisseur de données des demandes.</returns>
        private DemandeDataProvider CreerDataProvider(out MentorMatchDbContext context)
        {
            var options = new DbContextOptionsBuilder<MentorMatchDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            context = new MentorMatchDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            DemandeDataProvider demandeDataProvider = new DemandeDataProvider(context);

            return demandeDataProvider;
        }

        /// <summary>
        /// Crée un mentor valide pour les tests.
        /// </summary>
        private EtudiantMentor CreerMentor()
        {
            return new EtudiantMentor
            {
                Nom = "Tremblay",
                Prenom = "Sophie",
                Session = 5,
                Specialite = TypeSpecialite.Programmation,
                CompetencePrincipale = DomaineCompetence.AppWindows
            };
        }

        [Fact]
        public void AssignerMentor_DemandeExistante_MentorAssigne()
        {
            // Arrange
            DemandeDataProvider dataProvider = CreerDataProvider(out MentorMatchDbContext context);

            EtudiantMentor mentor = CreerMentor();
            DemandeMentorat demande = new DemandeMentorat("Aide avec MVVM", "J'ai besoin d'aide avec le patron MVVM",
                "1234567", DomaineCompetence.AppWindows, DateOnly.FromDateTime(DateTime.Now.AddDays(14)));

            context.EtudiantsMentors.Add(mentor);
            context.DemandesMentorat.Add(demande);
            context.SaveChanges();
            context.ChangeTracker.Clear();

            // Act
            dataProvider.AssignerMentor(demande.Id, mentor.Id);
            context.ChangeTracker.Clear();

            // Assert
            DemandeMentorat? demandeEnBd = context.DemandesMentorat.FirstOrDefault(d => d.Id == demande.Id);
            Assert.NotNull(demandeEnBd);
            Assert.Equal(mentor.Id, demandeEnBd.EtudiantMentorId);

            context.Database.CloseConnection();
            context.Dispose();
        }

        [Fact]
        public void GetDemandeParId_DemandeExistante_RetourneDemande()
        {
            // Arrange
            DemandeDataProvider dataProvider = CreerDataProvider(out MentorMatchDbContext context);

            DemandeMentorat demande = new DemandeMentorat("Aide avec MVVM", "J'ai besoin d'aide avec le patron MVVM",
                "1234567", DomaineCompetence.AppWindows, DateOnly.FromDateTime(DateTime.Now.AddDays(14)));

            context.DemandesMentorat.Add(demande);
            context.SaveChanges();
            context.ChangeTracker.Clear();

            // Act
            DemandeMentorat? resultat = dataProvider.GetDemandeParId(demande.Id);

            // Assert
            Assert.NotNull(resultat);
            Assert.Equal(demande.Id, resultat.Id);
            Assert.Equal("Aide avec MVVM", resultat.Titre);
            Assert.Equal(DomaineCompetence.AppWindows, resultat.Domaine);

            context.Database.CloseConnection();
            context.Dispose();
        }

        [Fact]
        public void SupprimerDemande_AvecMentor_DemandeSupprimeeMentorConserve()
        {
            // Arrange
            DemandeDataProvider dataProvider = CreerDataProvider(out MentorMatchDbContext context);

            EtudiantMentor mentor = CreerMentor();
            DemandeMentorat demande = new DemandeMentorat("Aide avec MVVM", "J'ai besoin d'aide avec le patron MVVM",
                "1234567", DomaineCompetence.AppWindows, DateOnly.FromDateTime(DateTime.Now.AddDays(14)));

            // Lien par navigation : au SaveChanges(), EF remplit EtudiantMentorId
            demande.EtudiantMentor = mentor;

            context.DemandesMentorat.Add(demande);
            context.SaveChanges();
            context.ChangeTracker.Clear();

            // Act
            dataProvider.SupprimerDemande(demande.Id);
            context.ChangeTracker.Clear();

            // Assert
            Assert.Empty(context.DemandesMentorat.ToList());

            EtudiantMentor? mentorEnBd = context.EtudiantsMentors.FirstOrDefault(m => m.Id == mentor.Id);
            Assert.NotNull(mentorEnBd);
            Assert.Equal("Sophie", mentorEnBd.Prenom);

            context.Database.CloseConnection();
            context.Dispose();
        }
    }
}
