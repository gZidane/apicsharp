using Microsoft.AspNetCore.Mvc;

namespace api1.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class HolaController : ControllerBase
    {

        // Ruta https://localhost:5001/api/hola
        [HttpGet]
        public IActionResult Mensaje()
        {
            return Ok(new { mensaje = "Api funcionando correctamente. By Gabriel Zidane" });
        }

        // Ruta https://localhost:5001/api/hola/saludo
        [HttpGet("saludo")]
        public IActionResult MensajeConQueryString([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return BadRequest(new { error = "Parametro faltante: nombre" });
            }

            return Ok(new { mensaje = $"Hola {nombre}, saludos desde la API" });
        }

        // Ruta https://localhost:5001/api/hola/usuario/Gabriel
        [HttpGet("usuario/{nombre}")]
        public IActionResult MensajePathParam(string nombre)
        {
            return Ok(new { mensaje = $"Hola {nombre}, saludos desde la API" });

        }




    }

}