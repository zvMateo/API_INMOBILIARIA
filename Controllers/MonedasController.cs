using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inmobiliaria_API.Data;   // ✅ DbContext
using Inmobiliaria_API.Models;
using Inmobiliaria_API.DTOs;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonedasController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public MonedasController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Listar todas las monedas con paginación
        [HttpGet("GetListaMonedas")]
        public async Task<IActionResult> GetListaMonedas(int page = 1, int pageSize = 5)
        {
            if (page <= 0 || pageSize <= 0)
                return BadRequest(new { Message = "Los parámetros de paginación deben ser mayores a 0." });

            var totalRegistros = await _db.Currenciesais.CountAsync();

            var monedasList = await _db.Currenciesais
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Symbol,
                    x.Active
                })
                .ToListAsync();

            var result = new
            {
                TotalRegistros = totalRegistros,
                PaginaActual = page,
                TamanoPagina = pageSize,
                TotalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize),
                Data = monedasList
            };

            return Ok(result);
        }

        // ✅ Obtener moneda por Id
        [HttpGet("GetListaMonedasById/{id}")]
        public async Task<IActionResult> GetListaMonedasById(int id)
        {
            var moneda = await _db.Currenciesais
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Symbol,
                    x.Active
                })
                .FirstOrDefaultAsync();

            if (moneda == null)
                return NotFound(new { Message = "La moneda no existe." });

            return Ok(moneda);
        }

        // ✅ Crear moneda
        [HttpPost("CrearMoneda")]
        public async Task<IActionResult> CrearMoneda([FromBody] MonedasCreateDTO monedaCreateDto)
        {
            if (monedaCreateDto == null)
                return BadRequest(new { Message = "Datos inválidos." });

            var nuevaMoneda = new Currenciesai
            {
                Name = monedaCreateDto.Name,
                Symbol = monedaCreateDto.Symbol,
                Active = monedaCreateDto.Active ?? true
            };

            await _db.Currenciesais.AddAsync(nuevaMoneda);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetListaMonedasById), new { id = nuevaMoneda.Id }, new
            {
                nuevaMoneda.Id,
                nuevaMoneda.Name,
                nuevaMoneda.Symbol,
                nuevaMoneda.Active
            });
        }

        // ✅ Actualizar moneda
        [HttpPut("ActualizarMoneda/{id}")]
        public async Task<IActionResult> ActualizarMoneda(int id, [FromBody] MonedasUpdateDTO monedaUpdateDto)
        {
            if (monedaUpdateDto == null || id <= 0)
                return BadRequest(new { Message = "Datos inválidos." });

            var monedaExistente = await _db.Currenciesais.FindAsync(id);
            if (monedaExistente == null)
                return NotFound(new { Message = "La moneda no existe." });

            monedaExistente.Name = monedaUpdateDto.Name ?? monedaExistente.Name;
            monedaExistente.Symbol = monedaUpdateDto.Symbol ?? monedaExistente.Symbol;
            monedaExistente.Active = monedaUpdateDto.Active ?? monedaExistente.Active;

            _db.Currenciesais.Update(monedaExistente);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                Message = "Moneda actualizada correctamente.",
                monedaExistente.Id,
                monedaExistente.Name,
                monedaExistente.Symbol,
                monedaExistente.Active
            });
        }

        // ✅ Eliminar moneda
        [HttpDelete("EliminarMoneda/{id}")]
        public async Task<IActionResult> EliminarMoneda(int id)
        {
            var monedaExistente = await _db.Currenciesais.FindAsync(id);
            if (monedaExistente == null)
                return NotFound(new { Message = "La moneda no existe." });

            _db.Currenciesais.Remove(monedaExistente);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Moneda eliminada correctamente.", Id = id });
        }
    }
}
