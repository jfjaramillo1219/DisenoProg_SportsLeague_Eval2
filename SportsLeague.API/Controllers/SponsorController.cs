using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SportsLeague.API.DTOs.Request;
using SportsLeague.API.DTOs.Response;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Services;

namespace SportsLeague.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SponsorController : ControllerBase
    {
        private readonly ISponsorService _sponsorService;
        private readonly IMapper _mapper;

        public SponsorController(ISponsorService sponsorService, IMapper mapper)
        {
            _sponsorService = sponsorService;
            _mapper = mapper;
        }

        // ==========================================
        // 1. CRUD BÁSICO DE SPONSOR (5 Endpoints)
        // ==========================================

        // GET: api/Sponsor
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sponsors = await _sponsorService.GetAllAsync();
            var response = _mapper.Map<IEnumerable<SponsorResponseDTO>>(sponsors);
            return Ok(response);
        }

        // GET: api/Sponsor/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sponsor = await _sponsorService.GetByIdAsync(id);
            if (sponsor == null) return NotFound(new { message = "Patrocinador no encontrado." });

            var response = _mapper.Map<SponsorResponseDTO>(sponsor);
            return Ok(response);
        }

        // POST: api/Sponsor
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SponsorRequestDTO request)
        {
            try
            {
                var entity = _mapper.Map<Sponsor>(request);
                var created = await _sponsorService.CreateAsync(entity);
                var response = _mapper.Map<SponsorResponseDTO>(created);

                // Retorna 201 Created
                return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
            }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); } // 409 Conflict
        }

        // PUT: api/Sponsor/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SponsorRequestDTO request)
        {
            try
            {
                var existingSponsor = await _sponsorService.GetByIdAsync(id);
                if (existingSponsor == null) return NotFound(new { message = "Patrocinador no encontrado." });

                _mapper.Map(request, existingSponsor);
                await _sponsorService.UpdateAsync(existingSponsor);

                return NoContent(); // 204 No Content
            }
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); } // 409 Conflict
        }

        // DELETE: api/Sponsor/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sponsor = await _sponsorService.GetByIdAsync(id);
            if (sponsor == null) return NotFound(new { message = "Patrocinador no encontrado." });

            await _sponsorService.DeleteAsync(id);
            return NoContent(); // 204 No Content
        }

        // ==========================================
        // 2. ENDPOINTS DE VINCULACIÓN (3 Endpoints)
        // ==========================================

        // GET: api/Sponsor/{id}/tournaments
        [HttpGet("{id}/tournaments")]
        public async Task<IActionResult> GetTournaments(int id)
        {
            try
            {
                var links = await _sponsorService.GetTournamentsBySponsorIdAsync(id);
                var response = _mapper.Map<IEnumerable<TournamentSponsorResponseDTO>>(links);
                return Ok(response);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); } // 404 si el sponsor no existe
        }

        // POST: api/Sponsor/{id}/tournaments
        [HttpPost("{id}/tournaments")]
        public async Task<IActionResult> LinkToTournament(int id, [FromBody] TournamentSponsorRequestDTO request)
        {
            try
            {
                var newLink = await _sponsorService.LinkToTournamentAsync(id, request.TournamentId, request.ContractAmount);
                var response = _mapper.Map<TournamentSponsorResponseDTO>(newLink);

                return StatusCode(201, response); // 201 Created
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); } // 404 Not Found
            catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); } // 409 Conflict
        }

        // DELETE: api/Sponsor/{id}/tournaments/{tid}
        [HttpDelete("{id}/tournaments/{tid}")]
        public async Task<IActionResult> UnlinkFromTournament(int id, int tid)
        {
            try
            {
                await _sponsorService.UnlinkFromTournamentAsync(id, tid);
                return NoContent(); // 204 No Content
            }
            catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); } // 404 Not Found
        }
    }
}