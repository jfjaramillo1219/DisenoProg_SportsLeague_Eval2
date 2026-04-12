namespace SportsLeague.Domain.Entities
{
    public class TournamentSponsor : AuditBase
    {
        public int TournamentId { get; set; }
        public int SponsorId { get; set; }

        // --- Campos nuevos requeridos por la rúbrica ---
        public decimal ContractAmount { get; set; }
        public DateTime JoinedAt { get; set; }

        public Tournament? Tournament { get; set; }
        public Sponsor? Sponsor { get; set; }
    }
}