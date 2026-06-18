using Microsoft.AspNetCore.Mvc;
using PracticaAPI_03.Context;
using Microsoft.EntityFrameworkCore;

namespace PracticaAPI_03.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AutorizacionesController : ControllerBase
    {
        private readonly ModelContext _context;
        public AutorizacionesController(ModelContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Autorizacion>>> GetAutorizaciones()
        {
            try
            {
                var autorizaciones = await _context.Autorizaciones
                    .OrderByDescending(a => a.created_at)
                    .AsNoTracking()
                    .ToListAsync();
                if (autorizaciones == null || autorizaciones.Count == 0)
                {
                    return NotFound("No se encontraron autorizaciones.");
                }
                return Ok(autorizaciones);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Autorizacion>> PostAutorizacion(Autorizacion autorizacion)
        {
            try
            {
                _context.Autorizaciones.Add(autorizacion);
                await _context.SaveChangesAsync();
                return CreatedAtAction("GetAutorizaciones", new { id = autorizacion.id }, autorizacion);
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return StatusCode(500, ex.Message);
            }

        }

        [HttpPost("Masivo")]
        public async Task<ActionResult> PostAutorizacionesMasivo(List<Autorizacion> autorizaciones)
        {
            try
            {
                _context.Autorizaciones.AddRange(autorizaciones);
                await _context.SaveChangesAsync();
                return Ok("Autorizaciones creadas exitosamente");
            }
            catch (Exception ex)
            {
                // Log the exception (ex) here if needed
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPatch]
        public async Task<ActionResult> UpdateAutorizacion(Autorizacion autorizacion)
        {
            try
            {
                Autorizacion? existente = await _context.Autorizaciones.FirstOrDefaultAsync(a => a.id == autorizacion.id);
                if (existente != null)
                {
                    existente.nombreAfiliado = autorizacion.nombreAfiliado;
                    existente.documentoAfiliado = autorizacion.documentoAfiliado;
                    existente.idServicioAutorizado = autorizacion.idServicioAutorizado;
                    existente.estado = autorizacion.estado;
                    existente.updated_at = DateTime.UtcNow;
                    _context.Update(existente);
                    await _context.SaveChangesAsync();
                    return Ok("Autorización actualizada");
                }
                else
                {
                    return NotFound("Autorización no encontrada");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(404, ex.Message);
            }
        }
    }
}
