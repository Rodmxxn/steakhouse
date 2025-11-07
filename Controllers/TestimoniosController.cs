using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteakHouse.API.Data;
using SteakHouse.API.Models;

namespace SteakHouse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestimoniosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestimoniosController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/testimonios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetTestimonios()
        {
            var testimonios = await _context.Testimonios
                .Include(t => t.Usuario)
                .OrderByDescending(t => t.Fecha)
                .Select(t => new
                {
                    t.Id,
                    t.Nombre,
                    t.Comentario,
                    t.Rating,
                    t.Fecha,
                    Usuario = t.Usuario != null ? t.Usuario.Nombre : null
                })
                .ToListAsync();

            return Ok(testimonios);
        }

        // ✅ GET: api/testimonios/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetTestimonio(int id)
        {
            var testimonio = await _context.Testimonios
                .Include(t => t.Usuario)
                .Where(t => t.Id == id)
                .Select(t => new
                {
                    t.Id,
                    t.Nombre,
                    t.Comentario,
                    t.Rating,
                    t.Fecha,
                    Usuario = t.Usuario != null ? t.Usuario.Nombre : null
                })
                .FirstOrDefaultAsync();

            if (testimonio == null)
                return NotFound(new { mensaje = "Comentario no encontrado." });

            return Ok(testimonio);
        }

        // ✅ POST: api/testimonios
        [HttpPost]
        public async Task<ActionResult> CrearTestimonio([FromBody] Testimonio nuevo)
        {
            if (string.IsNullOrWhiteSpace(nuevo.Nombre) || string.IsNullOrWhiteSpace(nuevo.Comentario))
                return BadRequest(new { mensaje = "Nombre y comentario son obligatorios." });

            nuevo.Fecha = DateTime.Now;

            _context.Testimonios.Add(nuevo);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Gracias por tu comentario.", nuevo.Id });
        }

        // ✅ PUT: api/testimonios/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> EditarTestimonio(int id, [FromBody] Testimonio editado)
        {
            var testimonio = await _context.Testimonios.FindAsync(id);
            if (testimonio == null)
                return NotFound(new { mensaje = "Testimonio no encontrado." });

            testimonio.Comentario = editado.Comentario ?? testimonio.Comentario;
            testimonio.Rating = editado.Rating;
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Testimonio actualizado correctamente." });
        }

        // ✅ DELETE: api/testimonios/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> EliminarTestimonio(int id)
        {
            var testimonio = await _context.Testimonios.FindAsync(id);
            if (testimonio == null)
                return NotFound(new { mensaje = "Testimonio no encontrado." });

            _context.Testimonios.Remove(testimonio);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Testimonio eliminado correctamente." });
        }
    }
}
