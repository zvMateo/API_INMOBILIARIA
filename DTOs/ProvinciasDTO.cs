using Inmobiliaria_API.Models;

namespace Inmobiliaria_API.DTOs
{
    public class ProvinciasDTO
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public bool? Active { get; set; }

        public virtual ICollection<Localitiesai> Localitiesais { get; set; } = new List<Localitiesai>();
    }
    public class ProvinciasDTOCreate
    {
        public string? Name { get; set; }
        public bool? Active { get; set; }
    }
    public class ProvinciasDTOUpdate
    {
        public string? Name { get; set; }
        public bool? Active { get; set; }
    }
    public class ProvinciasDTODelete
    {
        public long Id { get; set; }
    }
}
