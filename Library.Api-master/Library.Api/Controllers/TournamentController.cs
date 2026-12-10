using esportTournamentApi.Entities;
using esportTournamentApi.Services;
using Microsoft.AspNetCore.Mvc;
using esportTournamentApi.Dtos;
namespace esportTournamentApi.Controllers
{
    [ApiController]
    [Route("api/tournaments")]
    public class TournamentController : ControllerBase
    {
        private readonly TournamentServices _service;

        public TournamentController(TournamentServices service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Tournament>>> GetAll()
        {
            List<Tournament> tournaments = await _service.GetAllAsync();

            return Ok(tournaments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tournament>> GetById(int id)
        {
            Tournament? tournament = await _service.GetByIdAsync(id);

            if (tournament is null)
                return NotFound();

            return Ok(tournament);
        }
        [HttpPost]
        public async Task<ActionResult<Tournament>> Create(TournamentDto dto)
        {
            Tournament tournament = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = tournament.Id },
                tournament);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TournamentDto dto)
        {
            bool updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}