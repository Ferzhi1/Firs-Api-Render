using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TareasController : ControllerBase
    {
        // Lista sencilla en memoria para pruebas
        private static readonly List<Tarea> _tareas = new()
        {
            new Tarea(1, "Crear API en .NET 11", true),
            new Tarea(2, "Configurar Docker y GitHub Actions", true),
            new Tarea(3, "Actualizar API automáticamente en Render", false)
        };

        // 1. Listar todas las tareas: GET /api/tareas
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_tareas);
        }

        // 2. Buscar una tarea por ID: GET /api/tareas/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea is null)
                return NotFound(new { Mensaje = $"No se encontró la tarea con ID {id}" });

            return Ok(tarea);
        }

        // 3. Crear una tarea nueva: POST /api/tareas
        [HttpPost]
        public IActionResult Create([FromBody] CrearTareaRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Titulo))
                return BadRequest(new { Mensaje = "El título es obligatorio" });

            var nuevoId = _tareas.Any() ? _tareas.Max(t => t.Id) + 1 : 1;
            var nuevaTarea = new Tarea(nuevoId, request.Titulo, false);
            _tareas.Add(nuevaTarea);

            return CreatedAtAction(nameof(GetById), new { id = nuevoId }, nuevaTarea);
        }
    }

    public record Tarea(int Id, string Titulo, bool Completada);
    public record CrearTareaRequest(string Titulo);
}
