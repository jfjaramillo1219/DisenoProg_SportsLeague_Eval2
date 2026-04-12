using System.Text.RegularExpressions;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Interfaces.Services;

namespace SportsLeague.API.Services
{
    public class SponsorService : ISponsorService
    {
        private readonly ISponsorRepository _sponsorRepository;
        private readonly ITournamentSponsorRepository _tournamentSponsorRepository;
        private readonly IGenericRepository<Tournament> _tournamentRepository;

        public SponsorService(
            ISponsorRepository sponsorRepository,
            ITournamentSponsorRepository tournamentSponsorRepository,
            IGenericRepository<Tournament> tournamentRepository)
        {
            _sponsorRepository = sponsorRepository;
            _tournamentSponsorRepository = tournamentSponsorRepository;
            _tournamentRepository = tournamentRepository;
        }

        public async Task<IEnumerable<Sponsor>> GetAllAsync() => await _sponsorRepository.GetAllAsync();

        public async Task<Sponsor?> GetByIdAsync(int id) => await _sponsorRepository.GetByIdAsync(id);

        public async Task<Sponsor> CreateAsync(Sponsor sponsor)
        {
            await ValidateSponsorAsync(sponsor);
            sponsor.CreatedAt = DateTime.UtcNow;
            return await _sponsorRepository.CreateAsync(sponsor);
        }

        public async Task UpdateAsync(Sponsor sponsor)
        {
            await ValidateSponsorAsync(sponsor, isUpdate: true);
            sponsor.UpdatedAt = DateTime.UtcNow;
            await _sponsorRepository.UpdateAsync(sponsor);
        }

        public async Task DeleteAsync(int id)
        {
            await _sponsorRepository.DeleteAsync(id);
        }

        // --- MÉTODOS DE VINCULACIÓN ---

        public async Task<IEnumerable<TournamentSponsor>> GetTournamentsBySponsorIdAsync(int sponsorId)
        {
            var sponsorExists = await _sponsorRepository.GetByIdAsync(sponsorId);
            if (sponsorExists == null) throw new KeyNotFoundException("El patrocinador no existe.");

            return await _tournamentSponsorRepository.GetTournamentsBySponsorIdAsync(sponsorId);
        }

        public async Task<TournamentSponsor> LinkToTournamentAsync(int sponsorId, int tournamentId, decimal contractAmount)
        {
            if (contractAmount <= 0)
                throw new InvalidOperationException("El monto del contrato debe ser mayor a 0.");

            var sponsor = await _sponsorRepository.GetByIdAsync(sponsorId);
            if (sponsor == null) throw new KeyNotFoundException("El patrocinador no existe.");

            var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
            if (tournament == null) throw new KeyNotFoundException("El torneo no existe.");

            var exists = await _tournamentSponsorRepository.ExistsAsync(tournamentId, sponsorId);
            if (exists) throw new InvalidOperationException("Este patrocinador ya está vinculado a este torneo.");

            var newLink = new TournamentSponsor
            {
                SponsorId = sponsorId,
                TournamentId = tournamentId,
                ContractAmount = contractAmount,
                JoinedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            return await _tournamentSponsorRepository.CreateAsync(newLink);
        }

        public async Task UnlinkFromTournamentAsync(int sponsorId, int tournamentId)
        {
            var link = await _tournamentSponsorRepository.GetSpecificLinkAsync(tournamentId, sponsorId);
            if (link == null) throw new KeyNotFoundException("La vinculación no existe.");

            await _tournamentSponsorRepository.DeleteAsync(link.Id);
        }

        // --- VALIDACIONES PRIVADAS ---
        private async Task ValidateSponsorAsync(Sponsor sponsor, bool isUpdate = false)
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(sponsor.ContactEmail))
                throw new InvalidOperationException("El formato del correo electrónico no es válido.");

            var existing = await _sponsorRepository.ExistsByNameAsync(sponsor.Name);
            if (existing)
            {
                if (!isUpdate || (isUpdate && (await _sponsorRepository.GetByIdAsync(sponsor.Id))?.Name != sponsor.Name))
                {
                    throw new InvalidOperationException($"Ya existe un patrocinador con el nombre '{sponsor.Name}'.");
                }
            }
        }
    }
}