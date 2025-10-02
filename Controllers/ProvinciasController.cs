using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inmobiliaria_API.Data;
using Inmobiliaria_API.Models;
using Inmobiliaria_API.DTOs;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProvinciasController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public ProvinciasController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ GET: Listar provincias (con paginación y sus localidades)
        [HttpGet("GetListaProvincias")]
        public async Task<IActionResult> GetListaProvincias(int page = 1, int pageSize = 10)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest(new { Message = "Parámetros de paginación inválidos." });

            var totalRegistros = await _db.Provincesais.CountAsync();

            var provincias = await _db.Provincesais
                .Include(p => p.Localitiesais)
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProvinciasDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Active = p.Active,
                    Localitiesais = p.Localitiesais.ToList()
                })
                .ToListAsync();

            return Ok(new
            {
                TotalRegistros = totalRegistros,
                PaginaActual = page,
                TamanoPagina = pageSize,
                TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize),
                Data = provincias
            });
        }

        // ✅ GET: Provincia por Id
        [HttpGet("GetProvinciaById/{id}")]
        public async Task<IActionResult> GetProvinciaById(int id)
        {
            var provincia = await _db.Provincesais
                .Include(p => p.Localitiesais)
                .Where(p => p.Id == id)
                .Select(p => new ProvinciasDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Active = p.Active,
                    Localitiesais = p.Localitiesais.ToList()
                })
                .FirstOrDefaultAsync();

            if (provincia == null)
                return NotFound(new { Message = "Provincia no encontrada." });

            return Ok(provincia);
        }

        // ✅ POST: Crear provincia
        [HttpPost("CrearProvincia")]
        public async Task<IActionResult> CrearProvincia([FromBody] ProvinciasDTOCreate model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Name))
                return BadRequest(new { Message = "Datos inválidos." });

            var nuevaProvincia = new Provincesai
            {
                Name = model.Name,
                Active = model.Active ?? true
            };

            await _db.Provincesais.AddAsync(nuevaProvincia);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProvinciaById), new { id = nuevaProvincia.Id }, nuevaProvincia);
        }

        // ✅ PUT: Actualizar provincia
        [HttpPut("ActualizarProvincia/{id}")]
        public async Task<IActionResult> ActualizarProvincia(int id, [FromBody] ProvinciasDTOUpdate model)
        {
            var provinciaExistente = await _db.Provincesais.FindAsync(id);

            if (provinciaExistente == null)
                return NotFound(new { Message = "Provincia no encontrada." });

            provinciaExistente.Name = model.Name ?? provinciaExistente.Name;
            provinciaExistente.Active = model.Active ?? provinciaExistente.Active;

            _db.Provincesais.Update(provinciaExistente);
            await _db.SaveChangesAsync();

            return Ok(provinciaExistente);
        }

        // ✅ DELETE: Eliminar provincia
        [HttpDelete("EliminarProvincia/{id}")]
        public async Task<IActionResult> EliminarProvincia(int id)
        {
            var provincia = await _db.Provincesais
                .Include(p => p.Localitiesais)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (provincia == null)
                return NotFound(new { Message = "Provincia no encontrada." });

            // Si tiene localidades asociadas, eliminarlas primero
            if (provincia.Localitiesais.Any())
                _db.Localitiesais.RemoveRange(provincia.Localitiesais);

            _db.Provincesais.Remove(provincia);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Provincia eliminada correctamente.", Id = id });
        }
    }
}
