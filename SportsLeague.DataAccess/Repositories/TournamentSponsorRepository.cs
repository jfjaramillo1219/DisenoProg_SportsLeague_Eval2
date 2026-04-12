using Microsoft.EntityFrameworkCore;
using SportsLeague.DataAccess.Context;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;

namespace SportsLeague.DataAccess.Repositories
{
    public class TournamentSponsorRepository : GenericRepository<TournamentSponsor>, ITournamentSponsorRepository
    {
        private readonly LeagueDbContext _leagueDbContext;

        public TournamentSponsorRepository(LeagueDbContext context) : base(context)
        {
            _leagueDbContext = context;
        }

        public async Task<bool> ExistsAsync(int tournamentId, int sponsorId)
        {
            return await _leagueDbContext.TournamentSponsors
                .AnyAsync(ts => ts.TournamentId == tournamentId && ts.SponsorId == sponsorId);
        }

        // Obtiene todos los torneos a los que está vinculado un patrocinador (incluyendo los nombres para el DTO)
        public async Task<IEnumerable<TournamentSponsor>> GetTournamentsBySponsorIdAsync(int sponsorId)
        {
            return await _leagueDbContext.TournamentSponsors
                .Include(ts => ts.Tournament)
                .Include(ts => ts.Sponsor)
                .Where(ts => ts.SponsorId == sponsorId)
                .ToListAsync();
        }

        // Busca una vinculación específica para poder eliminarla
        public async Task<TournamentSponsor?> GetSpecificLinkAsync(int tournamentId, int sponsorId)
        {
            return await _leagueDbContext.TournamentSponsors
                .FirstOrDefaultAsync(ts => ts.TournamentId == tournamentId && ts.SponsorId == sponsorId);
        }
    }
}