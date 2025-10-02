using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inmobiliaria_API.Data;
using Inmobiliaria_API.Models;
using Inmobiliaria_API.DTOs;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropiedadesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public PropiedadesController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ✅ Listar propiedades (sin Active en el filtro)
        [HttpGet("GetListaPropiedades")]
        public async Task<IActionResult> GetListaPropiedades(int page = 1)
        {
            const int pageSize = 5; // 🔹 Cuántos items por página
            if (page < 1) page = 1;

            var totalItems = await _db.Propertiesais.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var propiedades = await _db.Propertiesais
                .Include(p => p.CurrencyNavigation)
                .Include(p => p.TypepropertyNavigation)
                .Include(p => p.OperationpropertyNavigation)
                .Include(p => p.ZoneNavigation)
                .OrderBy(p => p.Id) // Opcional: orden por ID
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    Tipo = p.TypepropertyNavigation!.Name,
                    Operacion = p.OperationpropertyNavigation!.Name,
                    Zona = p.ZoneNavigation!.Name,
                    Precio = (p.CurrencyNavigation!.Symbol ?? "") + " " + p.Price
                })
                .ToListAsync();

            return Ok(new
            {
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = pageSize,
                TotalItems = totalItems,
                Items = propiedades
            });
        }

        // ✅ Obtener propiedad por ID
        [HttpGet("GetListaPropiedadesById/{id}")]
        public async Task<IActionResult> GetListaPropiedadesById(int id)
        {
            var propiedad = await _db.Propertiesais
                .Include(p => p.CurrencyNavigation)
                .Include(p => p.TypepropertyNavigation)
                .Include(p => p.OperationpropertyNavigation)
                .Include(p => p.ZoneNavigation)
                .Include(p => p.Propertiesimagesais)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (propiedad == null)
                return NotFound();

            return Ok(propiedad);
        }

        // ✅ Crear propiedad
        [HttpPost("CreatePropiedades")]
        public async Task<IActionResult> CreatePropiedad(PropiedadCreateDto model)
        {
            var nueva = new Propertiesai
            {
                Name = model.Name,
                Detail = model.Detail,
                Price = model.Price,
                Room = model.Room,
                Size = model.Size,
                Furnished = model.Furnished,
                Pet = model.Pet,
                Parking = model.Parking,
                Terrace = model.Terrace,
                Typepropertyid = model.Typepropertyid,
                Operationpropertyid = model.Operationpropertyid,
                Zoneid = model.Zoneid,
                Address = model.Address,
                Lat = model.Lat,
                Lng = model.Lng,
                Currencyid = model.Currencyid,
                Whatsapp = model.Whatsapp,
                Email = model.Email,
                Active = true
            };

            _db.Propertiesais.Add(nueva);
            await _db.SaveChangesAsync();

            if (model.Imagenes != null && model.Imagenes.Any())
            {
                var imagenes = model.Imagenes.Select(url => new Propertiesimagesai
                {
                    Propertyid = nueva.Id,
                    Url = url,
                    Active = true
                });

                _db.Propertiesimagesais.AddRange(imagenes);
                await _db.SaveChangesAsync();
            }

            return Ok(new { Message = "Propiedad creada", Id = nueva.Id });
        }

        // ✅ Actualizar propiedad
        [HttpPut("UpdatePropiedades/{id}")]
        public async Task<IActionResult> UpdatePropiedad(int id, PropiedadUpdateDto model)
        {
            var propiedad = await _db.Propertiesais
                .Include(p => p.Propertiesimagesais)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (propiedad == null)
                return NotFound();

            propiedad.Name = model.Name ?? propiedad.Name;
            propiedad.Detail = model.Detail ?? propiedad.Detail;
            propiedad.Price = model.Price ?? propiedad.Price;
            propiedad.Room = model.Room ?? propiedad.Room;
            propiedad.Size = model.Size ?? propiedad.Size;
            propiedad.Furnished = model.Furnished ?? propiedad.Furnished;
            propiedad.Pet = model.Pet ?? propiedad.Pet;
            propiedad.Parking = model.Parking ?? propiedad.Parking;
            propiedad.Terrace = model.Terrace ?? propiedad.Terrace;
            propiedad.Whatsapp = model.Whatsapp ?? propiedad.Whatsapp;
            propiedad.Email = model.Email ?? propiedad.Email;
            propiedad.Typepropertyid = model.Typepropertyid ?? propiedad.Typepropertyid;
            propiedad.Operationpropertyid = model.Operationpropertyid ?? propiedad.Operationpropertyid;
            propiedad.Zoneid = model.Zoneid ?? propiedad.Zoneid;
            propiedad.Currencyid = model.Currencyid ?? propiedad.Currencyid;

            // 🔄 Actualizo imágenes
            if (model.Imagenes != null)
            {
                _db.Propertiesimagesais.RemoveRange(propiedad.Propertiesimagesais);

                var nuevas = model.Imagenes.Select(url => new Propertiesimagesai
                {
                    Propertyid = id,
                    Url = url,
                    Active = true
                });

                _db.Propertiesimagesais.AddRange(nuevas);
            }

            await _db.SaveChangesAsync();
            return Ok(new { Message = "Propiedad actualizada" });
        }

        // ❌ Eliminar (BORRADO FÍSICO)
        [HttpDelete("DeleteListaPropiedadesById/{id}")]
        public async Task<IActionResult> DeleteListaPropiedadesById(int id)
        {
            var propiedad = await _db.Propertiesais
                .Include(p => p.Propertiesimagesais)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (propiedad == null)
                return NotFound();

            _db.Propertiesimagesais.RemoveRange(propiedad.Propertiesimagesais);
            _db.Propertiesais.Remove(propiedad);
            await _db.SaveChangesAsync();

            return Ok(new { Message = "Propiedad eliminada definitivamente" });
        }
    }
}
