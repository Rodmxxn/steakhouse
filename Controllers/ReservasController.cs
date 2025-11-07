using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteakHouse.API.Data;
using SteakHouse.API.Models;

namespace SteakHouse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservasController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/reservas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Reserva>>> GetReservas()
        {
            return await _context.Reservas
                .OrderByDescending(r => r.FechaHora)
                .ToListAsync();
        }

        // ✅ GET: api/reservas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Reserva>> GetReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);

            if (reserva == null)
                return NotFound(new { mensaje = "Reserva no encontrada." });

            return Ok(reserva);
        }

        // ✅ POST: api/reservas
        [HttpPost]
        public async Task<ActionResult> CrearReserva([FromBody] Reserva nueva)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(nueva.Nombre) || string.IsNullOrWhiteSpace(nueva.Email))
                return BadRequest(new { mensaje = "El nombre y el correo son obligatorios." });

            if (nueva.Personas < 1 || nueva.Personas > 20)
                return BadRequest(new { mensaje = "El número de personas debe ser entre 1 y 20." });

            if (nueva.FechaHora < DateTime.Now)
                return BadRequest(new { mensaje = "La fecha de la reserva no puede ser en el pasado." });

            try
            {
                _context.Reservas.Add(nueva);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetReserva), new { id = nueva.Id }, nueva);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // ✅ PUT: api/reservas/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> ActualizarReserva(int id, [FromBody] Reserva actualizada)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
                return NotFound(new { mensaje = "Reserva no encontrada." });

            reserva.Nombre = actualizada.Nombre;
            reserva.Email = actualizada.Email;
            reserva.Telefono = actualizada.Telefono;
            reserva.FechaHora = actualizada.FechaHora;
            reserva.Personas = actualizada.Personas;
            reserva.Estado = actualizada.Estado;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Reserva actualizada correctamente." });
        }

        // ✅ DELETE: api/reservas/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
                return NotFound(new { mensaje = "Reserva no encontrada." });

            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Reserva eliminada correctamente." });
        }

        // ✅ PUT: api/reservas/{id}/confirmar
        [HttpPut("{id}/confirmar")]
        public async Task<ActionResult> ConfirmarReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
                return NotFound(new { mensaje = "Reserva no encontrada." });

            reserva.Estado = "Confirmada";
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Reserva confirmada correctamente." });
        }

        // ✅ PUT: api/reservas/{id}/cancelar
        [HttpPut("{id}/cancelar")]
        public async Task<ActionResult> CancelarReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null)
                return NotFound(new { mensaje = "Reserva no encontrada." });

            reserva.Estado = "Cancelada";
            await _context.SaveChangesAsync();
            return Ok(new { mensaje = "Reserva cancelada correctamente." });
        }

    }
}
