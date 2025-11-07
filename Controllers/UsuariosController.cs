using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SteakHouse.API.Data;
using SteakHouse.API.Models;

namespace SteakHouse.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetUsuarios()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Rol)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Email,
                    u.Telefono,
                    Rol = new { u.Rol.Id, u.Rol.Nombre },
                    u.FechaRegistro
                })
                .OrderByDescending(u => u.FechaRegistro)
                .ToListAsync();

            return Ok(usuarios);
        }

        // ✅ GET: api/usuarios/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUsuario(Guid id)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.Email,
                    u.Telefono,
                    Rol = new { u.Rol.Id, u.Rol.Nombre },
                    u.FechaRegistro
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(usuario);
        }

        // ⚙️ (Opcional futuro: eliminar usuarios)
        // [HttpDelete("{id}")]
        // public async Task<ActionResult> DeleteUsuario(Guid id)
        // {
        //     var usuario = await _context.Usuarios.FindAsync(id);
        //     if (usuario == null)
        //         return NotFound(new { mensaje = "Usuario no encontrado." });

        //     _context.Usuarios.Remove(usuario);
        //     await _context.SaveChangesAsync();
        //     return Ok(new { mensaje = "Usuario eliminado correctamente." });
        // }
    }
}
