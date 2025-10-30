using Microsoft.AspNetCore.Mvc;
using Prog5_3C2025_Parcial1.Data;
using Prog5_3C2025_Parcial1.Models;
using System.Linq;

namespace Prog5_3C2025_Parcial1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ObtenerLibrosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ObtenerLibrosController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ LISTAR TODOS LOS LIBROS
        [HttpGet("Listar")]
        public IActionResult GetLibros()
        {
            var lista = _context.Libros.ToList();
            return Ok(lista);
        }

        // ✅ BUSCAR LIBRO por Título, Categoría o Disponibilidad
        [HttpGet("Buscar")]
        public IActionResult BuscarLibro(string valor)
        {
            if (string.IsNullOrEmpty(valor))
                return Ok(_context.Libros.ToList());

            var lista = _context.Libros
                .Where(l =>
                    l.Titulo.Contains(valor) ||
                    l.CategoriaId.ToString().Contains(valor) ||
                    l.Disponibilidad.ToString().Contains(valor)
                )
                .ToList();

            return Ok(lista);
        }
    }
}
