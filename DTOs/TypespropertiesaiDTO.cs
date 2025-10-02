using Inmobiliaria_API.Models;

namespace Inmobiliaria_API.DTOs
{
    public class TypespropertiesaiDTO
    {
        public long Id { get; set; }   // 👈 corregido a long

        public string? Name { get; set; }

        public bool? Active { get; set; }

        public virtual ICollection<Propertiesai> Propertiesais { get; set; } = new List<Propertiesai>();
    }

    public class TypespropertiesaiCreateDTO
    {
        public string? Name { get; set; }
        public bool? Active { get; set; }
    }

    public class TypespropertiesaiUpdateDTO
    {
        public string? Name { get; set; }
        public bool? Active { get; set; }
    }

    public class TypespropertiesaiDeleteDTO
    {
        public long Id { get; set; }   // 👈 corregido a long
    }
}
