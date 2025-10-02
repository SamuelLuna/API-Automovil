// Repositories/IAutomovilRepository.cs
using AutomovilAPI.Models;

namespace AutomovilAPI.Repositories
{
    public interface IAutomovilRepository
    {
        Task<List<Automovil>> GetAllAsync();
        Task<Automovil?> GetByIdAsync(int id);
        Task<Automovil?> GetByChasisAsync(string chasis);
        Task AddAsync(Automovil automovil);
        void Update(Automovil automovil);
        void Remove(Automovil automovil);
        Task<bool> SaveChangesAsync();
    }
}
