using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inmobiliaria_API.Data;
using Inmobiliaria_API.Models;
using Inmobiliaria_API.DTOs;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocalidadesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public LocalidadesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Listar localidades con provincia
        [HttpGet("GetListaLocalidades")]
        public async Task<IActionResult> GetListaLocalidades(int page = 1, int pageSize = 5)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest(new { Message = "Los parámetros de paginación deben ser mayores a 0." });

            var totalRegistros = await _db.Localitiesais.CountAsync();

            var localidadesList = await _db.Localitiesais
                .Include(l => l.Province) // 👈 Incluye provincia
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Active,
                    ProvinceId = x.Provinceid,
                    Provincia = x.Province != null ? x.Province.Name : null
                })
                .ToListAsync();

            return Ok(new
            {
                TotalRegistros = totalRegistros,
                PaginaActual = page,
                TamanoPagina = pageSize,
                TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize),
                Data = localidadesList
            });
        }

        // ✅ Obtener localidad por Id con provincia
        [HttpGet("GetListaLocalidadesById/{id}")]
        public async Task<IActionResult> GetListaLocalidadesById(long id)
        {
            var localidad = await _db.Localitiesais
                .Include(l => l.Province)
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Active,
                    ProvinceId = x.Provinceid,
                    Provincia = x.Province != null ? x.Province.Name : null
                })
                .FirstOrDefaultAsync();

            if (localidad == null)
                return NotFound(new { Message = "La localidad no existe" });

            return Ok(localidad);
        }

        // ✅ Crear localidad (asignando provincia)
        [HttpPost("CrearLocalidad")]
        public async Task<IActionResult> CrearLocalidad([FromBody] LocalidadesCreateDTO model)
        {
            if (model == null)
                return BadRequest(new { Message = "Datos inválidos" });

            // Validar provincia existente
            var provincia = await _db.Provincesais.FindAsync(model.Provinceid);
            if (provincia == null)
                return NotFound(new { Message = "La provincia indicada no existe" });

            var nuevaLocalidad = new Localitiesai
            {
                Name = model.Name,
                Active = model.Active ?? true,
                Provinceid = model.Provinceid
            };

            await _db.Localitiesais.AddAsync(nuevaLocalidad);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetListaLocalidadesById), new { id = nuevaLocalidad.Id }, nuevaLocalidad);
        }

        // ✅ Actualizar localidad (incluye provincia)
        [HttpPut("ActualizarLocalidad/{id}")]
        public async Task<IActionResult> ActualizarLocalidad(long id, [FromBody] LocalidadesUpdateDTO model)
        {
            if (model == null)
                return BadRequest(new { Message = "Datos inválidos." });

            var localidadExistente = await _db.Localitiesais
                .Include(l => l.Province)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (localidadExistente == null)
                return NotFound(new { Message = "La localidad no existe." });

            // Validar provincia si se pasa
            if (model.Provinceid.HasValue)
            {
                var provincia = await _db.Provincesais.FindAsync(model.Provinceid.Value);
                if (provincia == null)
                    return NotFound(new { Message = "La provincia indicada no existe" });

                localidadExistente.Provinceid = model.Provinceid;
            }

            localidadExistente.Name = model.Name ?? localidadExistente.Name;
            localidadExistente.Active = model.Active ?? localidadExistente.Active;

            _db.Localitiesais.Update(localidadExistente);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                localidadExistente.Id,
                localidadExistente.Name,
                localidadExistente.Active,
                Provincia = localidadExistente.Province?.Name
            });
        }



        // ✅ Eliminar localidad (y sus zonas asociadas si existen)
        [HttpDelete("EliminarLocalidad/{id}")]
        public async Task<IActionResult> EliminarLocalidad(long id)
        {
            var localidadExistente = await _db.Localitiesais
                .Include(l => l.Zonesais)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (localidadExistente == null)
                return NotFound(new { Message = "La localidad no existe." });

            if (localidadExistente.Zonesais.Any())
                _db.Zonesais.RemoveRange(localidadExistente.Zonesais);

            _db.Localitiesais.Remove(localidadExistente);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Localidad eliminada correctamente", Id = id });
        }
    }
}
