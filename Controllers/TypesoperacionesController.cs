using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inmobiliaria_API.Data;
using Inmobiliaria_API.Models;
using Inmobiliaria_API.DTOs;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TypesoperacionesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public TypesoperacionesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Listar operaciones con paginación
        [HttpGet("GetListaTiposOperaciones")]
        public async Task<IActionResult> GetListaTiposOperaciones(int page = 1, int pageSize = 5)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest(new { Message = "Parámetros de paginación inválidos." });

            var totalRegistros = await _db.Operationspropertiesais.CountAsync();

            var operacionesList = await _db.Operationspropertiesais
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

            return Ok(new
            {
                TotalRegistros = totalRegistros,
                PaginaActual = page,
                TamanoPagina = pageSize,
                TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize),
                Data = operacionesList
            });
        }

        // ✅ Obtener operación por Id
        [HttpGet("GetListaTiposOperacionesById/{id}")]
        public async Task<IActionResult> GetListaTiposOperacionesById(int id)
        {
            var operacion = await _db.Operationspropertiesais
                .FirstOrDefaultAsync(x => x.Id == id);

            if (operacion == null)
                return NotFound(new { Message = "La operación no existe." });

            return Ok(new
            {
                operacion.Id,
                operacion.Name,
                operacion.Active
            });
        }

        // ✅ Crear operación
        [HttpPost("CrearTipoOperacion")]
        public async Task<IActionResult> CrearTipoOperacion([FromBody] createTypesOperacionesDTO model)
        {
            if (model == null)
                return BadRequest(new { Message = "Datos inválidos." });

            var nuevaOperacion = new Operationspropertiesai
            {
                Name = model.Name,
                Active = model.Active ?? true
            };

            await _db.Operationspropertiesais.AddAsync(nuevaOperacion);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetListaTiposOperacionesById), new { id = nuevaOperacion.Id }, nuevaOperacion);
        }

        // ✅ Actualizar operación
        [HttpPut("ActualizarTipoOperacion/{id}")]
        public async Task<IActionResult> ActualizarTipoOperacion(int id, [FromBody] updateTypesOperacionesDTO model)
        {
            if (model == null || id <= 0)
                return BadRequest(new { Message = "Datos inválidos." });

            var operacionExistente = await _db.Operationspropertiesais.FindAsync(id);
            if (operacionExistente == null)
                return NotFound(new { Message = "La operación no existe." });

            operacionExistente.Name = model.Name ?? operacionExistente.Name;
            operacionExistente.Active = model.Active ?? operacionExistente.Active;

            _db.Operationspropertiesais.Update(operacionExistente);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Operación actualizada correctamente.", operacionExistente });
        }

        // ✅ Eliminar operación
        [HttpDelete("EliminarTipoOperacion/{id}")]
        public async Task<IActionResult> EliminarTipoOperacion(int id)
        {
            var operacionExistente = await _db.Operationspropertiesais.FindAsync(id);
            if (operacionExistente == null)
                return NotFound(new { Message = "La operación no existe." });

            _db.Operationspropertiesais.Remove(operacionExistente);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Operación eliminada correctamente.", Id = id });
        }
    }
}
