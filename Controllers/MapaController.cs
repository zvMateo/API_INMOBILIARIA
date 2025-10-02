using Inmobiliaria_API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapaController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public MapaController(ApplicationDbContext db)
        {
            _db = db;
        }

        // 🔹 Filtros iniciales (sidebar)
        [HttpGet("GetFiltros")]
        public IActionResult GetFiltros()
        {
            var tiposPropiedades = _db.Typespropertiesais
                .Where(x => x.Active == true)
                .Select(x => new { x.Id, x.Name })
                .ToList();

            var tiposOperaciones = _db.Operationspropertiesais
                .Where(x => x.Active == true)
                .Select(x => new { x.Id, x.Name })
                .ToList();

            var localidades = _db.Localitiesais
                .Where(x => x.Active == true)
                .Select(x => new { x.Id, x.Name, x.Provinceid })
                .ToList();

            var zonas = _db.Zonesais
                .Where(x => x.Active == true)
                .Select(x => new { x.Id, x.Name, x.Localityid })
                .ToList();

            var monedas = _db.Currenciesais
                .Where(x => x.Active == true)
                .Select(x => new { x.Id, x.Name, x.Symbol })
                .ToList();

            return Ok(new
            {
                TiposPropiedades = tiposPropiedades,
                TiposOperaciones = tiposOperaciones,
                Localidades = localidades,
                Zonas = zonas,
                Monedas = monedas
            });
        }

        // 🔹 Propiedades con filtros avanzados
        [HttpGet("GetPropiedadesByFilter")]
        public IActionResult GetPropiedadesByFilter(
            [FromQuery] List<int>? tipoPropiedadId,
            [FromQuery] List<int>? tipoOperacionId,
            [FromQuery] List<long>? localidadId,
            [FromQuery] List<long>? zonaId,
            [FromQuery] List<int>? monedaId,
            [FromQuery] decimal? precioMin,
            [FromQuery] decimal? precioMax,
            [FromQuery] int? superficieMin,
            [FromQuery] int? superficieMax,
            [FromQuery] int? habitaciones,
            [FromQuery] bool? cochera,
            [FromQuery] bool? terraza,
            [FromQuery] bool? mascotas,
            [FromQuery] bool? amoblado)
        {
            var query = _db.Propertiesais
                .Include(p => p.TypepropertyNavigation)
                .Include(p => p.OperationpropertyNavigation)
                .Include(p => p.CurrencyNavigation)
                .Include(p => p.ZoneNavigation)
                .Include(p => p.Propertiesimagesais)
                .Where(p => p.Active == true)
                .AsQueryable();

            // 📌 Filtros múltiples básicos
            if (tipoPropiedadId != null && tipoPropiedadId.Any())
                query = query.Where(p => tipoPropiedadId.Contains(p.Typepropertyid ?? 0));

            if (tipoOperacionId != null && tipoOperacionId.Any())
                query = query.Where(p => tipoOperacionId.Contains(p.Operationpropertyid ?? 0));

            if (localidadId != null && localidadId.Any())
                query = query.Where(p => localidadId.Contains(p.ZoneNavigation.Localityid ?? 0));

            if (zonaId != null && zonaId.Any())
                query = query.Where(p => zonaId.Contains(p.Zoneid ?? 0));

            if (monedaId != null && monedaId.Any())
                query = query.Where(p => monedaId.Contains(p.Currencyid ?? 0));

            // 📌 Filtros avanzados
            if (precioMin.HasValue)
                query = query.Where(p => p.Price != null && p.Price >= precioMin.Value);

            if (precioMax.HasValue)
                query = query.Where(p => p.Price != null && p.Price <= precioMax.Value);

            if (superficieMin.HasValue)
                query = query.Where(p => p.Size >= superficieMin.Value);

            if (superficieMax.HasValue)
                query = query.Where(p => p.Size <= superficieMax.Value);

            if (habitaciones.HasValue)
                query = query.Where(p => p.Room >= habitaciones.Value);

            if (cochera == true)
                query = query.Where(p => p.Parking == true);

            if (terraza == true)
                query = query.Where(p => p.Terrace == true);

            if (mascotas == true)
                query = query.Where(p => p.Pet == true);

            if (amoblado == true)
                query = query.Where(p => p.Furnished == true);

            var propiedades = query.Select(p => new
            {
                p.Id,
                p.Name,
                p.Detail,
                p.Address,
                p.Lat,
                p.Lng,
                p.Price,
                p.Room,
                p.Size,
                p.Furnished,
                p.Pet,
                p.Parking,
                p.Terrace,
                p.Whatsapp,
                p.Email,
                Moneda = p.CurrencyNavigation.Name,
                Simbolo = p.CurrencyNavigation.Symbol,
                TipoPropiedad = p.TypepropertyNavigation.Name,
                TipoOperacion = p.OperationpropertyNavigation.Name,
                Zona = p.ZoneNavigation.Name,
                Imagenes = p.Propertiesimagesais.Select(i => i.Url).ToList()
            }).ToList();

            return Ok(propiedades);
        }

        // 🔹 Endpoint detalle de propiedad (popup expandido)
        [HttpGet("GetPropiedad/{id}")]
        public IActionResult GetPropiedad(long id)
        {
            var propiedad = _db.Propertiesais
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Detail,
                    p.Address,
                    p.Lat,
                    p.Lng,
                    p.Price,
                    p.Room,
                    p.Size,
                    p.Furnished,
                    p.Pet,
                    p.Parking,
                    p.Terrace,

                    // 📞 Contacto
                    p.Whatsapp,
                    p.Email,

                    // 💲 Moneda
                    Moneda = p.CurrencyNavigation != null ? p.CurrencyNavigation.Name : null,
                    Simbolo = p.CurrencyNavigation != null ? p.CurrencyNavigation.Symbol : null,

                    // 📑 Navegaciones
                    TipoPropiedad = p.TypepropertyNavigation != null ? p.TypepropertyNavigation.Name : null,
                    TipoOperacion = p.OperationpropertyNavigation != null ? p.OperationpropertyNavigation.Name : null,
                    Zona = p.ZoneNavigation != null ? p.ZoneNavigation.Name : null,

                    // 🖼️ Imágenes
                    Imagenes = p.Propertiesimagesais.Select(i => i.Url).ToList()
                })
                .AsNoTracking()
                .FirstOrDefault();

            if (propiedad == null)
                return NotFound();

            return Ok(propiedad);
        }
    }
}
