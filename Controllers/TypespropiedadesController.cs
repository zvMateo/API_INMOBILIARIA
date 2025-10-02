using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inmobiliaria_API.Data;   // Para ApplicationDbContext
using Inmobiliaria_API.Models; // Para Propertiesai y Propertiesimagesai
using Inmobiliaria_API.DTOs;
using Microsoft.EntityFrameworkCore.Metadata.Internal;   // Para PropiedadDto, PropiedadCreateUpdateDto


namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypespropiedadesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public TypespropiedadesController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("GetListaTiposPropiedades")]
        public async Task<IActionResult> GetListaTiposPropiedades(int page = 1)
        {
            const int pageSize = 5; // 👈 siempre 5 registros por página

            var totalRegistros = await _db.Typespropertiesais.CountAsync();

            var tiposPropiedadesList = await _db.Typespropertiesais
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Active
                })
                .ToListAsync();

            var result = new
            {
                TotalRegistros = totalRegistros,
                PaginaActual = page,
                TamanoPagina = pageSize,
                TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize),
                Data = tiposPropiedadesList
            };

            return Ok(result);
        }


        [HttpGet("GetListaTiposPropiedadesById")]


        public async Task<IActionResult> GetListaTiposPropiedadesById(int Id)
        {
            var tiposPropiedadesList = _db.Typespropertiesais.OrderByDescending(x => x.Id)
            .Where(x => x.Id == Id)
                .OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Active
                }).ToList();
            return Ok(tiposPropiedadesList);
        }

        [HttpPost("CrearTipoPropiedad")]
        public async Task<IActionResult> CrearTipoPropiedad([FromBody] TypespropertiesaiCreateDTO tipoPropiedadCreateDto)
        {
            if (tipoPropiedadCreateDto == null)
            {
                return BadRequest();
            }
            var nuevoTipoPropiedad = new Typespropertiesai
            {
                Name = tipoPropiedadCreateDto.Name,
                Active = tipoPropiedadCreateDto.Active
            };
            await _db.Typespropertiesais.AddAsync(nuevoTipoPropiedad);
            await _db.SaveChangesAsync();
            return Ok(nuevoTipoPropiedad);
        }

        [HttpPut("ActualizarTipoPropiedad/{id:int}")]
        public async Task<IActionResult> ActualizarTipoPropiedad(
    [FromRoute] int id,
    [FromBody] TypespropertiesaiUpdateDTO dto)
        {
            if (dto == null) return BadRequest();

            var entity = await _db.Typespropertiesais.FindAsync(id);
            if (entity == null) return NotFound();

            entity.Name = dto.Name;
            entity.Active = dto.Active;

            await _db.SaveChangesAsync();

            return Ok(new { entity.Id, entity.Name, entity.Active });
        }


        [HttpDelete("EliminarTipoPropiedad/{id}")]
        public async Task<IActionResult> EliminarTipoPropiedad(int id)
        {
            if (id <= 0)
                return BadRequest();

            var tipoPropiedadExistente = await _db.Typespropertiesais.FindAsync(id);
            if (tipoPropiedadExistente == null)
                return NotFound();

            _db.Typespropertiesais.Remove(tipoPropiedadExistente);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}

