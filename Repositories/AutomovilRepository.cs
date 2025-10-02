// Repositories/AutomovilRepository.cs
using AutomovilAPI.Data;
using AutomovilAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AutomovilAPI.Repositories
{
    public class AutomovilRepository : IAutomovilRepository
    {
        private readonly AppDbContext _ctx;
        public AutomovilRepository(AppDbContext ctx) => _ctx = ctx;

        public async Task AddAsync(Automovil automovil) => await _ctx.Automoviles.AddAsync(automovil);

        public async Task<List<Automovil>> GetAllAsync() => await _ctx.Automoviles.AsNoTracking().ToListAsync();

        public async Task<Automovil?> GetByIdAsync(int id) => await _ctx.Automoviles.FindAsync(id);

        public async Task<Automovil?> GetByChasisAsync(string chasis) =>
            await _ctx.Automoviles.FirstOrDefaultAsync(a => a.NumeroChasis == chasis);

        public void Remove(Automovil automovil) => _ctx.Automoviles.Remove(automovil);

        public void Update(Automovil automovil) => _ctx.Automoviles.Update(automovil);

        public async Task<bool> SaveChangesAsync() => (await _ctx.SaveChangesAsync()) > 0;
    }
}
