using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebEstudianteApi.Entities;

namespace WebEstudianteApi.Controllers
{
    [ApiController]
    [Route("v1/EstudianteManagement/[controller]")]
    public class EstudianteController : ControllerBase
    {
        private readonly EstudianteDbContext DbContext;
        public EstudianteController(EstudianteDbContext _DbContext)
        {
            this.DbContext = _DbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Estudiante>>> Get()
        {
            List<Estudiante> lista = null;
            lista = await DbContext.Estudiante.ToListAsync();
            if (lista == null || lista.Count == 0)
            {
                return new NoContentResult();
            }
            return Ok(lista);
        }

        [HttpGet("{id}", Name = "GetEstudiante")]
        public async Task<ActionResult<Estudiante>> GetEstudiante(string id)
        {
            var estudiante = await DbContext.Estudiante.FirstOrDefaultAsync(e => e.EstudianteID == id);
            if (estudiante == null)
            {
                return new NoContentResult();
            }
            return Ok(estudiante);
        }

        [HttpPost]
        public async Task<ActionResult<Estudiante>> Post([FromBody] Estudiante value)
        {
            value.EstudianteID = Guid.NewGuid().ToString().ToUpper();
            await DbContext.Estudiante.AddAsync(value);
            await DbContext.SaveChangesAsync();
            return new CreatedAtRouteResult("GetEstudiante", new { id = value.EstudianteID }, value);
        }

        [HttpDelete("{id}", Name = "DeleteEstudiante")]
        public async Task<ActionResult<Estudiante>> Delete(string id)
        {
            Estudiante estudiante = await DbContext.Estudiante.FirstOrDefaultAsync(e => e.EstudianteID == id);
            if (estudiante == null)
            {
                return NotFound();
            }
            else
            {
                DbContext.Estudiante.Remove(estudiante);
                await DbContext.SaveChangesAsync();
                return estudiante;
            }
        }

        [HttpPut("{id}", Name = "UpdateEstudiante")]
        public async Task<ActionResult<Estudiante>> Put(string id, [FromBody] Estudiante value)
        {
            Estudiante estudiante = await DbContext.Estudiante.FirstOrDefaultAsync(e => e.EstudianteID == id);
            if (estudiante == null)
            {
                return BadRequest();
            }
            estudiante.Nombre = value.Nombre;
            estudiante.Carrera = value.Carrera;
            DbContext.Entry(estudiante).State = EntityState.Modified;
            await DbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
