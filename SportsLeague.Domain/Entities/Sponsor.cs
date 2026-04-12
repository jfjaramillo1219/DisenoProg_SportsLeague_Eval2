using SportsLeague.Domain.Enums;

namespace SportsLeague.Domain.Entities
{
    // Aquí está la magia: le decimos que herede de AuditBase
    public class Sponsor : AuditBase
    {
        // Como Id, CreatedAt y UpdatedAt ya vienen heredadas de AuditBase,
        // aquí solo ponemos las propiedades que son exclusivas del patrocinador:

        public string Name { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? WebsiteUrl { get; set; }
        public SponsorCategory Category { get; set; }
    }
}