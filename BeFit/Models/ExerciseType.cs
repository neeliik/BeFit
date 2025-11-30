using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "Nazwa ćwiczenia", Description = "Nazwa powinna mieć 3–50 znaków.")]
        public string Name { get; set; }
    }
}