using Microsoft.EntityFrameworkCore;
using SportsLeague.DataAccess.Context;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;

namespace SportsLeague.DataAccess.Repositories
{
    public class SponsorRepository : GenericRepository<Sponsor>, ISponsorRepository
    {
        // Le cambiamos el nombre a _leagueDbContext para que no choque con la clase base
        private readonly LeagueDbContext _leagueDbContext;

        public SponsorRepository(LeagueDbContext context) : base(context)
        {
            _leagueDbContext = context;
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            // Usamos nuestra variable renombrada
            return await _leagueDbContext.Sponsors.AnyAsync(s => s.Name == name);
        }
    }
}
