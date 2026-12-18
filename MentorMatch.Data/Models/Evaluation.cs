using System;
using System.Collections.Generic;
using System.Text;

namespace MentorMatch.Data.Models
{
    public class Evaluation
    {
        public int Id { get; set; }
        public int NoteGlobale { get; set; }
        public string CommentaireMentor { get; set; } = string.Empty;
        public string CommentaireEtudiant { get; set; } = string.Empty;

        // Relation 1:1 : côté dépendant (c'est lui qui porte la clé étrangère).
        // int (non nullable) : une évaluation appartient obligatoirement à une demande.
        public int DemandeMentoratId { get; set; }
        public DemandeMentorat? DemandeMentorat { get; set; }

    }
}
