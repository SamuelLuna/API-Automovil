// Services/AutomovilService.cs
using AutomovilAPI.Models;
using AutomovilAPI.Repositories;

namespace AutomovilAPI.Services
{
    public class AutomovilService : IAutomovilService
    {
        private readonly IAutomovilRepository _repo;
        public AutomovilService(IAutomovilRepository repo) => _repo = repo;

        public async Task<List<Automovil>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Automovil?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task<Automovil?> GetByChasisAsync(string chasis) => await _repo.GetByChasisAsync(chasis);

        public async Task<(bool Success, string? Error, Automovil? Created)> CreateAsync(Automovil automovil)
        {
            // Validaciones simples: unicidad
            var existingMotor = (await _repo.GetAllAsync()).FirstOrDefault(a => a.NumeroMotor == automovil.NumeroMotor);
            if (existingMotor != null) return (false, "NumeroMotor ya existe", null);

            var existingChasis = (await _repo.GetAllAsync()).FirstOrDefault(a => a.NumeroChasis == automovil.NumeroChasis);
            if (existingChasis != null) return (false, "NumeroChasis ya existe", null);

            await _repo.AddAsync(automovil);
            var saved = await _repo.SaveChangesAsync();
            return (saved, saved ? null : "Error al guardar", saved ? automovil : null);
        }

        public async Task<(bool Success, string? Error, Automovil? Updated)> UpdateAsync(Automovil automovil)
        {
            var existing = await _repo.GetByIdAsync(automovil.Id);
            if (existing == null) return (false, "No existe el automóvil", null);

            // Si cambian numeros, chequear unicidad
            if (!string.Equals(existing.NumeroMotor, automovil.NumeroMotor, StringComparison.OrdinalIgnoreCase))
            {
                var conflict = (await _repo.GetAllAsync()).FirstOrDefault(a => a.NumeroMotor == automovil.NumeroMotor && a.Id != automovil.Id);
                if (conflict != null) return (false, "NumeroMotor en uso por otro auto", null);
            }

            if (!string.Equals(existing.NumeroChasis, automovil.NumeroChasis, StringComparison.OrdinalIgnoreCase))
            {
                var conflict = (await _repo.GetAllAsync()).FirstOrDefault(a => a.NumeroChasis == automovil.NumeroChasis && a.Id != automovil.Id);
                if (conflict != null) return (false, "NumeroChasis en uso por otro auto", null);
            }

            existing.Marca = automovil.Marca;
            existing.Modelo = automovil.Modelo;
            existing.Color = automovil.Color;
            existing.Fabricacion = automovil.Fabricacion;
            existing.NumeroMotor = automovil.NumeroMotor;
            existing.NumeroChasis = automovil.NumeroChasis;

            _repo.Update(existing);
            var saved = await _repo.SaveChangesAsync();
            return (saved, saved ? null : "Error al actualizar", saved ? existing : null);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return (false, "No existe el automóvil");
            _repo.Remove(existing);
            var saved = await _repo.SaveChangesAsync();
            return (saved, saved ? null : "Error al eliminar");
        }
    }
}
