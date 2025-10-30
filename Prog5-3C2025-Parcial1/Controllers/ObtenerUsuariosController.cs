using Microsoft.AspNetCore.Mvc;
using Prog5_3C2025_Parcial1.Data;
using Prog5_3C2025_Parcial1.Models;
using System.Linq;

namespace Prog5_3C2025_Parcial1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObtenerUsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ObtenerUsuariosController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ LISTAR TODOS LOS USUARIOS
        [HttpGet("Listar")]
        public IActionResult GetUsuarios()
        {
            var lista = _context.Usuarios.ToList();
            return Ok(lista);
        }

        // ✅ BUSCAR USUARIO por Nombre, Correo o Estado
        [HttpGet("Buscar")]
        public IActionResult BuscarUsuario(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return Ok(_context.Usuarios.ToList());

            var lista = _context.Usuarios
                .Where(u =>
                    u.NombreCompleto.Contains(valor) ||
                    u.CorreoElectronico.Contains(valor) ||
                    u.Estado.Contains(valor)
                )
                .ToList();

            return Ok(lista);
        }
    }
}
