using SportsLeague.Domain.Entities;

namespace SportsLeague.Domain.Interfaces.Services
{
    public interface ITournamentSponsorService
    {
        Task<IEnumerable<TournamentSponsor>> GetAllAsync();
        Task<TournamentSponsor> CreateAsync(TournamentSponsor tournamentSponsor);
    }
}