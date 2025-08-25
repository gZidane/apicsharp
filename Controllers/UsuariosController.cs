using Microsoft.AspNetCore.Mvc;
using api1.Data;
using api1.Models;
using System.Linq;

namespace api1.Controllers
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

        // Ruta GET https://localhost:5001/api/usuarios
        [HttpGet]
        public IActionResult obtenerUsuarios()
        {
            var usuarios = _context.usuarios.ToList();

            return Ok(usuarios);
        }


    }
}