using Inmobiliaria_API.Models;

namespace Inmobiliaria_API.DTOs
{
    public class PropiedadDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Detail { get; set; }

        public int? Typepropertyid { get; set; }
        public string? Typeproperty { get; set; }

        public int? Operationpropertyid { get; set; }
        public string? Operationproperty { get; set; }

        public int? Zoneid { get; set; }
        public string? Zone { get; set; }

        public string? Address { get; set; }
        public string? Lat { get; set; }
        public string? Lng { get; set; }

        public long? ProvinciaId { get; set; }
        public string? Provincia { get; set; }

        public int? Currencyid { get; set; }
        public string? Currency { get; set; }

        public decimal? Price { get; set; }
        public int? Room { get; set; }
        public decimal? Size { get; set; }
        public bool? Furnished { get; set; }
        public bool? Pet { get; set; }
        public bool? Parking { get; set; }
        public bool? Terrace { get; set; }

        public string? Whatsapp { get; set; }
        public string? Email { get; set; }

        public bool? Active { get; set; }  // 👈 campo mapeado correctamente

        // 🔗 Navegaciones opcionales
        public virtual Currenciesai? CurrencyNavigation { get; set; }
        public virtual Operationspropertiesai? OperationpropertyNavigation { get; set; }
        public virtual ICollection<Propertiesimagesai> Propertiesimagesais { get; set; } = new List<Propertiesimagesai>();
        public virtual Typespropertiesai? TypepropertyNavigation { get; set; }
        public virtual Zonesai? ZoneNavigation { get; set; }
    }

    public class PropiedadCreateDto
    {
        public string Name { get; set; } = null!;
        public string? Detail { get; set; }

        public int Typepropertyid { get; set; }
        public int Operationpropertyid { get; set; }
        public int Zoneid { get; set; }
        public int Currencyid { get; set; }

        public decimal Price { get; set; }
        public int Room { get; set; }
        public decimal Size { get; set; }

        public bool Furnished { get; set; }
        public bool Pet { get; set; }
        public bool Parking { get; set; }
        public bool Terrace { get; set; }

        public string Address { get; set; } = null!;
        public string Lat { get; set; } = null!;
        public string Lng { get; set; } = null!;

        public string Whatsapp { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool? Active { get; set; }

        public List<string>? Imagenes { get; set; }
    }

    public class PropiedadUpdateDto
    {
        public string? Name { get; set; }
        public string? Detail { get; set; }

        public int? Typepropertyid { get; set; }
        public int? Operationpropertyid { get; set; }
        public int? Zoneid { get; set; }
        public int? Currencyid { get; set; }

        public decimal? Price { get; set; }
        public int? Room { get; set; }
        public decimal? Size { get; set; }

        public bool? Furnished { get; set; }
        public bool? Pet { get; set; }
        public bool? Parking { get; set; }
        public bool? Terrace { get; set; }

        public string? Address { get; set; }
        public string? Lat { get; set; }
        public string? Lng { get; set; }

        public string? Whatsapp { get; set; }
        public string? Email { get; set; }

        public bool? Active { get; set; }  // 👈 también en Update



        public List<string>? Imagenes { get; set; }
    }

    public class PropiedadDeleteDto
    {
        public int Id { get; set; }
    }
}
