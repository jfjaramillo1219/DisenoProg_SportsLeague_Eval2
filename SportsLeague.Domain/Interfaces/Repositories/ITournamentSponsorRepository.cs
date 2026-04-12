using SportsLeague.Domain.Entities;

namespace SportsLeague.Domain.Interfaces.Repositories
{
    public interface ITournamentSponsorRepository : IGenericRepository<TournamentSponsor>
    {
        Task<bool> ExistsAsync(int tournamentId, int sponsorId);

        // --- Nuevos métodos para cumplir la rúbrica ---
        Task<IEnumerable<TournamentSponsor>> GetTournamentsBySponsorIdAsync(int sponsorId);
        Task<TournamentSponsor?> GetSpecificLinkAsync(int tournamentId, int sponsorId);
    }
}