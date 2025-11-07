using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteakHouse.API.Data;
using SteakHouse.API.Models;

namespace SteakHouse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenuController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/Menu/categorias
        [HttpGet("categorias")]
        public async Task<ActionResult<IEnumerable<object>>> GetCategoriasConPlatos()
        {
            try
            {
                var categorias = await _context.Categorias
                    .Include(c => c.Platos)
                    .OrderBy(c => c.Id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Nombre,
                        c.Slug,
                        Platos = c.Platos
                            .Where(p => p.Disponible)
                            .Select(p => new
                            {
                                p.Id,
                                p.Nombre,
                                p.Slug,
                                p.Descripcion,
                                p.Precio,
                                p.ImagenPrincipal,
                                p.PuntoCoccion,
                                p.Disponible,
                                p.FechaCreacion
                            })
                            .ToList()
                    })
                    .ToListAsync();

                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el menú", error = ex.Message });
            }
        }
    }
}