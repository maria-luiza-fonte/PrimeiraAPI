using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeiraAPI.Data;
using PrimeiraAPI.Models;

namespace PrimeiraAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiciplinasCursosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DiciplinasCursosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/DiciplinasCursos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DiciplinaCurso>>> GetDiciplinasCursos()
        {
            return await _context.DiciplinasCursos.ToListAsync();
        }

        // GET: api/DiciplinasCursos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DiciplinaCurso>> GetDiciplinaCurso(Guid id)
        {
            var diciplinaCurso = await _context.DiciplinasCursos.FindAsync(id);

            if (diciplinaCurso == null)
            {
                return NotFound();
            }

            return diciplinaCurso;
        }

        // PUT: api/DiciplinasCursos/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDiciplinaCurso(Guid id, DiciplinaCurso diciplinaCurso)
        {
            if (id != diciplinaCurso.DiciplinaCursoId)
            {
                return BadRequest();
            }

            _context.Entry(diciplinaCurso).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DiciplinaCursoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/DiciplinasCursos
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DiciplinaCurso>> PostDiciplinaCurso(DiciplinaCurso diciplinaCurso)
        {
            _context.DiciplinasCursos.Add(diciplinaCurso);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDiciplinaCurso", new { id = diciplinaCurso.DiciplinaCursoId }, diciplinaCurso);
        }

        // DELETE: api/DiciplinasCursos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDiciplinaCurso(Guid id)
        {
            var diciplinaCurso = await _context.DiciplinasCursos.FindAsync(id);
            if (diciplinaCurso == null)
            {
                return NotFound();
            }

            _context.DiciplinasCursos.Remove(diciplinaCurso);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DiciplinaCursoExists(Guid id)
        {
            return _context.DiciplinasCursos.Any(e => e.DiciplinaCursoId == id);
        }
    }
}
