// Services/IAutomovilService.cs
using AutomovilAPI.Models;

namespace AutomovilAPI.Services
{
    public interface IAutomovilService
    {
        Task<List<Automovil>> GetAllAsync();
        Task<Automovil?> GetByIdAsync(int id);
        Task<Automovil?> GetByChasisAsync(string chasis);
        Task<(bool Success, string? Error, Automovil? Created)> CreateAsync(Automovil automovil);
        Task<(bool Success, string? Error, Automovil? Updated)> UpdateAsync(Automovil automovil);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }
}
