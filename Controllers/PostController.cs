using Microsoft.AspNetCore.Mvc;
using api1.Data;
using api1.Models;
using System.Linq;

using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace api1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class PostController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PostController(AppDbContext context)
        {
            _context = context;
        }

        // Ruta GET https://localhost:5001/api/post
        [HttpGet]
        public async Task<IActionResult> obtenerPosts()
        {
            var post = await _context.post
            .Select(p => new
            {
                p.id,
                p.texto,
                p.fecha,
                usuario = p.usuario.nombre
            })
            .ToListAsync();

            return Ok(post);
        }


    }
}