using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class PerformedExercise
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        [Required]
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }

        [Required]
        [Display(Name = "Obciążenie (kg)")]
        [Range(0.5, 500, ErrorMessage = "Wprowadź wartość od 0.5 do 500 kg.")]
        public double Weight { get; set; }

        [Required]
        [Display(Name = "Serie")]
        [Range(1, 50)]
        public int Sets { get; set; }

        [Required]
        [Display(Name = "Powtórzenia")]
        [Range(1, 200)]
        public int Reps { get; set; }

        public ExerciseType ExerciseType { get; set; }
        public TrainingSession TrainingSession { get; set; }
    }
}