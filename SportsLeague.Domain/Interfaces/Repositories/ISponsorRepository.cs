using SportsLeague.Domain.Entities;

namespace SportsLeague.Domain.Interfaces.Repositories
{
    public interface ISponsorRepository : IGenericRepository<Sponsor>
    {
        // Método específico que nos pide el taller para validar duplicados
        Task<bool> ExistsByNameAsync(string name);
    }
}