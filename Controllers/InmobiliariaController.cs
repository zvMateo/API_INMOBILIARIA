using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inmobiliaria_API.Data;   // Para ApplicationDbContext
using Inmobiliaria_API.Models; // Para Propertiesai y Propertiesimagesai
using Inmobiliaria_API.DTOs;

namespace Inmobiliaria_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InmobiliariaController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public InmobiliariaController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet("GetCountDashboard")]
        public async Task<CountsDashboardDTO> GetCountDashboard()
        {
            var propiedades = await _db.Propertiesais.CountAsync();
            var tipoPropiedades = await _db.Typespropertiesais.CountAsync();
            var tipoOperaciones = await _db.Operationspropertiesais.CountAsync();
            var zonas = await _db.Zonesais.CountAsync();
            var monedas = await _db.Currenciesais.CountAsync();
            var provincias = await _db.Provincesais.CountAsync();

            return new CountsDashboardDTO
            {
                Propiedades = propiedades,
                TiposPropiedades = tipoPropiedades,
                TiposOperaciones = tipoOperaciones,
                Zonas = zonas,
                Monedas = monedas,
                Provincias = provincias
            };
        }

        // ✅ Lista simple con joins básicos
        [HttpGet("GetListaPropiedades")]
        public async Task<IActionResult> GetListaPropiedades()
        {
            var propiedadesList = await _db.Propertiesais
                .Include(p => p.CurrencyNavigation)
                .Include(p => p.TypepropertyNavigation)
                .Include(p => p.OperationpropertyNavigation)
                .Include(p => p.ZoneNavigation)
                .OrderByDescending(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    Tipo = x.TypepropertyNavigation != null ? x.TypepropertyNavigation.Name : "",
                    Operacion = x.OperationpropertyNavigation != null ? x.OperationpropertyNavigation.Name : "",
                    Zona = x.ZoneNavigation != null ? x.ZoneNavigation.Name : "",
                    Moneda = x.CurrencyNavigation != null ? x.CurrencyNavigation.Name : "",
                    Simbolo = x.CurrencyNavigation != null ? x.CurrencyNavigation.Symbol : "",
                    Precio = x.Price
                })
                .ToListAsync();

            return Ok(propiedadesList);
        }

        // ✅ Detalle por Id con joins completos
        [HttpGet("GetListaPropiedadesById/{id}")]
        public async Task<IActionResult> GetListaPropiedadesById(int id)
        {
            var propiedad = await _db.Propertiesais
                .Include(p => p.CurrencyNavigation)
                .Include(p => p.TypepropertyNavigation)
                .Include(p => p.OperationpropertyNavigation)
                .Include(p => p.ZoneNavigation)
                    .ThenInclude(z => z.Locality)
                    .ThenInclude(l => l.Province)
                .Include(p => p.Propertiesimagesais)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (propiedad == null)
                return NotFound("Esa propiedad no existe");

            var detalle = new
            {
                propiedad.Id,
                propiedad.Name,
                propiedad.Detail,
                Tipo = propiedad.TypepropertyNavigation?.Name,
                Operacion = propiedad.OperationpropertyNavigation?.Name,
                Zona = propiedad.ZoneNavigation?.Name,
                Localidad = propiedad.ZoneNavigation?.Locality?.Name,
                Provincia = propiedad.ZoneNavigation?.Locality?.Province?.Name,
                Moneda = propiedad.CurrencyNavigation?.Name,
                Simbolo = propiedad.CurrencyNavigation?.Symbol,
                Precio = propiedad.Price,
                Habitaciones = propiedad.Room,
                Superficie = propiedad.Size,
                Amoblado = propiedad.Furnished,
                PermiteMascotas = propiedad.Pet,
                Cochera = propiedad.Parking,
                Terraza = propiedad.Terrace,
                propiedad.Address,
                propiedad.Lat,
                propiedad.Lng,
                propiedad.Whatsapp,
                propiedad.Email,
                Imagenes = propiedad.Propertiesimagesais.Select(i => i.Url).ToList()
            };

            return Ok(detalle);
        }
    }
}
