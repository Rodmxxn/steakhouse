using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteakHouse.API.Data;
using SteakHouse.API.Models;

namespace SteakHouse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactoController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/contacto
        // (Solo para ver los mensajes recibidos, útil para admin)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Contacto>>> GetMensajes()
        {
            return await _context.Contactos
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();
        }

        // ✅ GET: api/contacto/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Contacto>> GetMensaje(int id)
        {
            var mensaje = await _context.Contactos.FindAsync(id);
            if (mensaje == null)
                return NotFound(new { mensaje = "Mensaje no encontrado." });

            return Ok(mensaje);
        }

        // ✅ POST: api/contacto
        [HttpPost]
        public async Task<ActionResult> EnviarMensaje([FromBody] Contacto nuevo)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(nuevo.Nombre) ||
                string.IsNullOrWhiteSpace(nuevo.Email) ||
                string.IsNullOrWhiteSpace(nuevo.Mensaje))
            {
                return BadRequest(new { mensaje = "Nombre, correo y mensaje son obligatorios." });
            }

            try
            {
                nuevo.Fecha = DateTime.Now;
                nuevo.Atendido = false;

                _context.Contactos.Add(nuevo);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Mensaje enviado correctamente.", data = nuevo });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // ✅ PUT: api/contacto/{id}/atender
        // (Permite marcar el mensaje como atendido)
        [HttpPut("{id}/atender")]
        public async Task<ActionResult> MarcarComoAtendido(int id)
        {
            var mensaje = await _context.Contactos.FindAsync(id);
            if (mensaje == null)
                return NotFound(new { mensaje = "Mensaje no encontrado." });

            mensaje.Atendido = true;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Mensaje marcado como atendido." });
        }

        // ✅ DELETE: api/contacto/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarMensaje(int id)
        {
            var mensaje = await _context.Contactos.FindAsync(id);
            if (mensaje == null)
                return NotFound(new { mensaje = "Mensaje no encontrado." });

            _context.Contactos.Remove(mensaje);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Mensaje eliminado correctamente." });
        }
    }
}
