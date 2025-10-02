// Models/Automovil.cs
using System.ComponentModel.DataAnnotations;

namespace AutomovilAPI.Models
{
    public class Automovil
    {
        public int Id { get; set; } // autoincremental por EF

        [Required, StringLength(100)]
        public string Marca { get; set; }

        [Required, StringLength(100)]
        public string Modelo { get; set; }

        [Required, StringLength(50)]
        public string Color { get; set; }

        [Required]
        [Range(1886, 2100)] // 1886 = primer auto, hasta 2100 por seguridad
        public int Fabricacion { get; set; } // YYYY

        [Required, StringLength(100)]
        public string NumeroMotor { get; set; }

        [Required, StringLength(100)]
        public string NumeroChasis { get; set; }
    }
}
