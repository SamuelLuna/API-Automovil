namespace AutomovilAPI.Dto
{
    // Hacemos campos nullable para aceptar actualizaciones parciales aunque usamos PUT
    public class AutomovilUpdateDto
    {
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? Color { get; set; }
        public int? Fabricacion { get; set; }
        public string? NumeroMotor { get; set; }
        public string? NumeroChasis { get; set; }
    }
}
