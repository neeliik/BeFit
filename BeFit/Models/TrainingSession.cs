using System;
using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Początek treningu")]
        [DataType(DataType.DateTime)]
        public DateTime StartTime { get; set; }

        [Required]
        [Display(Name = "Koniec treningu")]
        [DataType(DataType.DateTime)]
        public DateTime EndTime { get; set; }

        // ustawiane automatycznie w kontrolerze
        public string UserId { get; set; }
    }
}