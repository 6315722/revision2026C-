using MentorMatch.Data.Models;
using MentorMatch.Data.Models.TypesEnum;
using MentorMatch.ViewModels.ViewModelsUtilitaires;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace MentorMatch.ViewModels
{
    public class DemandeViewModel : BaseViewModel
    {
        private readonly DemandeMentorat _demande;

        public DemandeViewModel(DemandeMentorat demande)
        {
            _demande = demande;
        }

        public int Id => _demande.Id;
        public List<string> ErreursTitre { get; private set; } = new();
        public List<string> ErreursDescription { get; private set; } = new();
        public List<string> ErreursNumeroEtudiant { get; private set; } = new();

        public bool ValiderTout()
        {
            var resultats = new List<ValidationResult>();
            bool valide = Validator.TryValidateObject(this, new ValidationContext(this), resultats, true);

            ErreursTitre = Messages(resultats, nameof(Titre));
            ErreursDescription = Messages(resultats, nameof(Description));
            ErreursNumeroEtudiant = Messages(resultats, nameof(NumeroEtudiant));

            RaisePropertyChanged(nameof(ErreursTitre));
            RaisePropertyChanged(nameof(ErreursDescription));
            RaisePropertyChanged(nameof(ErreursNumeroEtudiant));

            return valide;
        }

        private static List<string> Messages(List<ValidationResult> resultats, string propriete) =>
            resultats
                .Where(r => r.MemberNames.Contains(propriete))
                .Select(r => r.ErrorMessage ?? "")
                .ToList();
        

        [Required(ErrorMessage = "Le titre est obligatoire.")]
        [StringLength(100, MinimumLength = 5,
        ErrorMessage = "Le titre doit contenir entre 5 et 100 caractères.")]
        public string Titre
        {
            get => _demande.Titre;
            set
            {
                if (_demande.Titre != value)
                {
                    _demande.Titre = value;
                    RaisePropertyChanged();
                }
            }
        }

        [Required(ErrorMessage = "La description est obligatoire.")]
        [StringLength(500, MinimumLength = 10,
        ErrorMessage = "La description doit contenir entre 10 et 500 caractères.")]
        public string Description
        {
            get => _demande.Description;
            set
            {
                if (_demande.Description != value)
                {
                    _demande.Description = value;
                    RaisePropertyChanged();
                }
            }
        }
        [Required(ErrorMessage = "Le numéro d'étudiant est obligatoire.")]
        [RegularExpression(@"^\d{7}$",
        ErrorMessage = "Le numéro d'étudiant doit contenir exactement 7 chiffres.")]
        public string NumeroEtudiant
        {
            get => _demande.NumeroEtudiant;
            set
            {
                if (_demande.NumeroEtudiant != value)
                {
                    _demande.NumeroEtudiant = value;
                    RaisePropertyChanged();
                }
            }
        }

        public DomaineCompetence Domaine
        {
            get => _demande.Domaine;
            set
            {
                if (_demande.Domaine != value)
                {
                    _demande.Domaine = value;
                    RaisePropertyChanged();
                }
            }
        }

        public DateOnly DateFin
        {
            get => _demande.DateFin;
            set
            {
                if (_demande.DateFin != value)
                {
                    _demande.DateFin = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(DateFinFormatee));
                    RaisePropertyChanged(nameof(EstActive));
                    RaisePropertyChanged(nameof(Statut));
                    RaisePropertyChanged(nameof(CouleurStatut));
                }
            }
        }

        public int? EtudiantMentorId => _demande.EtudiantMentorId;

        // Propriétés calculées

        public string DateFinFormatee => _demande.DateFin.ToString("dd-MM-yyyy");

        /// <summary>
        /// Retourne vrai si la demande est active (la date de fin n'est pas dépassée)
        /// </summary>
        public bool EstActive
        {
            get
            {
                DateOnly aujourdhui = DateOnly.FromDateTime(DateTime.Now);
                return aujourdhui <= _demande.DateFin;
            }
        }

        /// <summary>
        /// Retourne vrai si un mentor est assigné à la demande
        /// </summary>
        public bool EstAssignee => _demande.EtudiantMentorId != null;

        // Sans Include : on n'a que la clé étrangère, mais pas l'objet
        /// <summary>
        /// Retourne le nom complet du mentor assigné ou "Aucun"
        /// </summary>
        public string NomCompletMentor
        {
            get
            {
                if (_demande.EtudiantMentor == null)
                {
                    return "Aucun";
                }

                return $"{_demande.EtudiantMentor.Prenom} {_demande.EtudiantMentor.Nom}";
            }
        }

        /// <summary>
        /// Retourne le statut de la demande
        /// </summary>
        public string Statut
        {
            get
            {
                if (EstActive && EstAssignee)
                {
                    return "En cours";
                }
                else if (EstActive)
                {
                    return "En attente";
                }
                else
                {
                    return "Terminée";
                }
            }
        }

        /// <summary>
        /// Retourne la couleur associée au statut.
        /// Couleurs foncées : contraste d'au moins 4,5:1 sur un fond clair.
        /// </summary>
        public string CouleurStatut
        {
            get
            {
                if (EstActive && EstAssignee)
                {
                    return "#0F7B0F"; // Vert
                }
                else if (EstActive)
                {
                    return "#8A4B00"; // Orange foncé
                }
                else
                {
                    return "#5C5C5C"; // Gris foncé
                }
            }
        }
    }
}
