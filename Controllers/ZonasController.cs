using Inmobiliaria_API.Data;
using Inmobiliaria_API.DTOs;
using Inmobiliaria_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZonasController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ZonasController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Listar zonas con su localidad asociada
        [HttpGet("GetListaZonas")]
        public async Task<IActionResult> GetListaZonas(int page = 1, int pageSize = 5)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest(new { Message = "Los parámetros de paginación deben ser mayores a 0." });

            var totalRegistros = await _db.Zonesais.CountAsync();

            var zonasList = await _db.Zonesais
                .Include(z => z.Locality)
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Active,
                    LocalidadId = x.Localityid,
                    Localidad = x.Locality != null ? x.Locality.Name : null
                })
                .ToListAsync();

            return Ok(new
            {
                TotalRegistros = totalRegistros,
                PaginaActual = page,
                TamanoPagina = pageSize,
                TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize),
                Data = zonasList
            });
        }

        // ✅ Obtener zona por Id con su localidad
        [HttpGet("GetListaZonasById/{id}")]
        public async Task<IActionResult> GetListaZonasById(int id)
        {
            var zona = await _db.Zonesais
                .Include(z => z.Locality)
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Active,
                    LocalidadId = x.Localityid,
                    Localidad = x.Locality != null ? x.Locality.Name : null
                })
                .FirstOrDefaultAsync();

            if (zona == null)
                return NotFound(new { Message = "La zona no existe." });

            return Ok(zona);
        }

        // ✅ Crear zona vinculada a una localidad
        [HttpPost("CrearZona")]
        public async Task<IActionResult> CrearZona([FromBody] ZonesaiCreateDTO model)
        {
            if (model == null || model.Localityid == null || model.Localityid <= 0)
                return BadRequest(new { Message = "Debe indicar la localidad." });

            var localidad = await _db.Localitiesais.FindAsync(model.Localityid);
            if (localidad == null)
                return NotFound(new { Message = "La localidad indicada no existe." });

            var nuevaZona = new Zonesai
            {
                Name = model.Name,
                Active = model.Active ?? true,
                Localityid = model.Localityid
            };

            await _db.Zonesais.AddAsync(nuevaZona);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetListaZonasById), new { id = nuevaZona.Id }, new
            {
                nuevaZona.Id,
                nuevaZona.Name,
                nuevaZona.Active,
                LocalidadId = nuevaZona.Localityid,
                Localidad = localidad.Name
            });
        }

        // ✅ Actualizar zona
        [HttpPut("ActualizarZona/{id:int}")]
        public async Task<IActionResult> ActualizarZona(int id, [FromBody] ZonesaiUpdateDTO model)
        {
            if (model == null)
                return BadRequest(new { Message = "Datos inválidos." });

            var zonaExistente = await _db.Zonesais.FindAsync(id);
            if (zonaExistente == null)
                return NotFound(new { Message = "La zona no existe." });

            var localidad = await _db.Localitiesais.FindAsync(model.Localityid);
            if (localidad == null)
                return NotFound(new { Message = "La localidad indicada no existe." });

            zonaExistente.Name = model.Name ?? zonaExistente.Name;
            zonaExistente.Active = model.Active ?? zonaExistente.Active;
            zonaExistente.Localityid = model.Localityid;

            await _db.SaveChangesAsync();

            return Ok(new
            {
                zonaExistente.Id,
                zonaExistente.Name,
                zonaExistente.Active,
                LocalidadId = zonaExistente.Localityid,
                Localidad = localidad.Name
            });
        }

        // ✅ Eliminar zona
        [HttpDelete("EliminarZona/{id}")]
        public async Task<IActionResult> EliminarZona(int id)
        {
            var zonaExistente = await _db.Zonesais.FindAsync(id);
            if (zonaExistente == null)
                return NotFound(new { Message = "La zona no existe." });

            _db.Zonesais.Remove(zonaExistente);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Zona eliminada correctamente", Id = id });
        }
    }
}
