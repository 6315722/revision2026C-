using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using Microsoft.EntityFrameworkCore;

namespace MentorMatch.Data.Data
{
    public class MentorDataProvider : IMentorDataProvider
    {
        // Nombre maximal de demandes actives par mentor
        private const int MaxDemandesActives = 2;

        private readonly MentorMatchDbContext _context;

        public MentorDataProvider(MentorMatchDbContext context)
        {
            _context = context;
        }

        public List<EtudiantMentor> GetTousMentorsAvecDemandes()
        {
            return _context.EtudiantsMentors
                .Include(m => m.Demandes)
                .OrderBy(m => m.Prenom)
                .ToList();
        }

        public int GetNombreTotalMentors()
        {
            return _context.EtudiantsMentors.Count();
        }

        /// <summary>
        /// Récupère les mentors qui peuvent être assignés à une demande du domaine donné.
        /// Un mentor est disponible si :
        ///   - sa compétence principale correspond au domaine de la demande;
        ///   - il a moins de 2 demandes actives. Une demande est active si sa date de fin
        ///     n'est pas encore dépassée (aujourd'hui inclus).
        /// Les demandes de chaque mentor doivent être chargées avec le mentor, puisque l'affichage
        /// de sa disponibilité (ex. : Disponible (1/2)) en a besoin.
        /// </summary>
        /// <param name="domaine">Le domaine de compétence de la demande</param>
        /// <returns>La liste des mentors disponibles, vide si aucun mentor n'est disponible</returns>
        public List<EtudiantMentor> GetMentorsDisponiblesPourDomaine(DomaineCompetence domaine)
        {
            DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);

            return _context.EtudiantsMentors
                .Include(m => m.Demandes)
                .Where(m => m.CompetencePrincipale == domaine
                            && m.Demandes.Count(d => aujourdhui <= d.DateFin) < MaxDemandesActives)
                .OrderBy(m => m.Prenom)
                .ToList();
        }
    }
}
