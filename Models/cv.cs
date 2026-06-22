using System;
using System.ComponentModel.DataAnnotations;

namespace CvAnalyzer.Api.Models
{
    public class Cv
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string CandidateName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Stockage textuel ou JSON des sections du CV
        public string Education { get; set; } = string.Empty; // Formations
        public string Experiences { get; set; } = string.Empty; // Expériences
        public string Skills { get; set; } = string.Empty; // Compétences
        public string Languages { get; set; } = string.Empty; // Langues

        // Résumé généré par l'IA
        public string AiSummary { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}