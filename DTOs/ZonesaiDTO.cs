using Inmobiliaria_API.Models;

namespace Inmobiliaria_API.DTOs
{
    public class ZonesaiDTO
    {
        public long Id { get; set; }   // 👈 corregido a long
        public string? Name { get; set; }
        public bool? Active { get; set; }

        public long? Localityid { get; set; }   // 👈 corregido a long
        public virtual Localitiesai? Locality { get; set; }

        public virtual ICollection<Propertiesai> Propertiesais { get; set; } = new List<Propertiesai>();
    }

    public class ZonesaiCreateDTO
    {
        public string? Name { get; set; }
        public bool? Active { get; set; }
        public long? Localityid { get; set; }   // 👈 corregido a long
    }

    public class ZonesaiUpdateDTO
    {
        public string? Name { get; set; }
        public bool? Active { get; set; }
        public long? Localityid { get; set; }   // 👈 corregido a long
    }

    public class ZonesaiDeleteDTO
    {
        public long Id { get; set; }   // 👈 corregido a long
    }
}
