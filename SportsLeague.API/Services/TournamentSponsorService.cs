using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Interfaces.Services;

namespace SportsLeague.API.Services
{
    public class TournamentSponsorService : ITournamentSponsorService
    {
        private readonly ITournamentSponsorRepository _repository;

        public TournamentSponsorService(ITournamentSponsorRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<TournamentSponsor>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<TournamentSponsor> CreateAsync(TournamentSponsor tournamentSponsor)
        {
            // Validación de Negocio: Verificar si el patrocinador ya está en el torneo
            var exists = await _repository.ExistsAsync(tournamentSponsor.TournamentId, tournamentSponsor.SponsorId);

            if (exists)
            {
                // Lanzamos el error que el Controlador va a atrapar para devolver un 409 Conflict
                throw new InvalidOperationException("Este patrocinador ya se encuentra registrado en este torneo.");
            }

            // Si no existe, le ponemos la fecha y lo creamos
            tournamentSponsor.CreatedAt = DateTime.UtcNow;

            return await _repository.CreateAsync(tournamentSponsor);
        }
    }
}