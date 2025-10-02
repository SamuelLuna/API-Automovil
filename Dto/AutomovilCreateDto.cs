// Dtos/AutomovilCreateDto.cs
using System.ComponentModel.DataAnnotations;

namespace AutomovilAPI.Dto
{
    public class AutomovilCreateDto
    {
        [Required] public string Marca { get; set; }
        [Required] public string Modelo { get; set; }
        [Required] public string Color { get; set; }
        [Required][Range(1886, 2100)] public int Fabricacion { get; set; }
        [Required] public string NumeroMotor { get; set; }
        [Required] public string NumeroChasis { get; set; }
    }
}
