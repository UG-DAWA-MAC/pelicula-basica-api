using Microsoft.AspNetCore.Mvc;
using PeliculaBasicaApi.Models;
using PeliculaBasicaApi.Services;

namespace PeliculaBasicaApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeliculasController : ControllerBase
    {
        private readonly PeliculaService _peliculaService;

        public PeliculasController(PeliculaService peliculaService)
        {
            _peliculaService = peliculaService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_peliculaService.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var pelicula = _peliculaService.ObtenerPorId(id);

            if (pelicula == null)
            {
                return NotFound();
            }

            return Ok(pelicula);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Pelicula nuevaPelicula)
        {
            var peliculaCreada = _peliculaService.Agregar(nuevaPelicula);

            return CreatedAtAction(nameof(GetById), new { id = peliculaCreada.Id }, peliculaCreada);
        }
    }
}
