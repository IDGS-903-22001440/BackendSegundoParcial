using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SegundoParcial.Data;
using SegundoParcial.Models;

namespace SegundoParcial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ParticipantesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ParticipantesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/participantes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Participante>>> GetParticipantes([FromQuery] string? search)
        {
            if (string.IsNullOrEmpty(search))
                return await _context.Participantes.ToListAsync();

            var resultados = await _context.Participantes
                .Where(p =>
                    p.Nombre.Contains(search) ||
                    p.Apellidos.Contains(search) ||
                    p.Email.Contains(search) ||
                    p.UsuarioTwitter.Contains(search) ||
                    p.Ocupacion.Contains(search))
                .ToListAsync();

            return resultados;
        }

        // GET: api/participantes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Participante>> GetParticipante(int id)
        {
            var participante = await _context.Participantes.FindAsync(id);
            if (participante == null)
                return NotFound();

            return participante;
        }

        // POST: api/participantes
        [HttpPost]
        public async Task<ActionResult<Participante>> PostParticipante(Participante participante)
        {
            _context.Participantes.Add(participante);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetParticipante), new { id = participante.Id }, participante);
        }

        // PUT: api/participantes/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutParticipante(int id, Participante participante)
        {
            if (id != participante.Id)
                return BadRequest();

            _context.Entry(participante).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Participantes.Any(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/participantes/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteParticipante(int id)
        {
            var participante = await _context.Participantes.FindAsync(id);
            if (participante == null)
                return NotFound();

            _context.Participantes.Remove(participante);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
