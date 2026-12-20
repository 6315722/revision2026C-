using MentorMatch.Data.Data;
using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MentorMatch.ViewModels.Pages
{
    public class FormulaireDemandeViewModel : BaseViewModel
    {
        private readonly IDemandeDataProvider _demandeDataProvider;

        // Valeurs de l'enum pour le ComboBox
        public List<DomaineCompetence> DomaineOptions { get; } =
            Enum.GetValues(typeof(DomaineCompetence)).Cast<DomaineCompetence>().ToList();

        private DemandeViewModel _demandeEdit;

        /// <summary>
        /// La demande affichée dans le formulaire.
        /// En modification, c'est une copie : si l'utilisateur annule, la demande affichée dans la liste n'est pas modifiée.
        /// </summary>
        public DemandeViewModel DemandeEdit
        {
            get { return _demandeEdit; }
            set
            {
                if (_demandeEdit != value)
                {
                    _demandeEdit = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TitrePage));
                }
            }
        }

        // Un Id à 0 signifie une nouvelle demande, sinon c'est une modification
        public string TitrePage
        {
            get
            {
                if (DemandeEdit.Id == 0)
                {
                    return "Ajouter une demande";
                }
                else
                {
                    return "Modifier une demande";
                }
            }
        }

        // Ajout : formulaire vide
        public FormulaireDemandeViewModel(IDemandeDataProvider demandeDataProvider)
        {
            _demandeDataProvider = demandeDataProvider;
            _demandeEdit = new DemandeViewModel(new DemandeMentorat());
        }

        public bool Enregistrer()
        {
            // TODO: Valider les données du formulaire

            // Validation : si invalide, les messages s'affichent et on arrête
            //if (!DemandeEdit.ValiderTout())
            //{
            //    return false;
            //}
            if (!DemandeEdit.ValiderTout())
                return false;

            if (DemandeEdit.Id == 0)
            {
                // TODO: Ajout d'une nouvelle demande
                var nouvelleDemande = new DemandeMentorat
                {
                    Titre = DemandeEdit.Titre,
                    Description = DemandeEdit.Description,
                    Domaine = DemandeEdit.Domaine,
                    DateFin = DemandeEdit.DateFin,
                    NumeroEtudiant = DemandeEdit.NumeroEtudiant,
                    EtudiantMentorId = DemandeEdit.EtudiantMentorId,
                };

                _demandeDataProvider.AjouterDemande(nouvelleDemande);
            }
            else
            {
                // TODO: Modification d'une demande existante
                // Modification d'une demande existante
                var demandeModifiee = new DemandeMentorat
                {
                    Id = DemandeEdit.Id,
                    NumeroEtudiant = DemandeEdit.NumeroEtudiant,
                    Titre = DemandeEdit.Titre,
                    Description = DemandeEdit.Description,
                    Domaine = DemandeEdit.Domaine,
                    DateFin = DemandeEdit.DateFin,
                };

                _demandeDataProvider.ModifierDemande(demandeModifiee);

            }

            return true;
        }
    }
}
