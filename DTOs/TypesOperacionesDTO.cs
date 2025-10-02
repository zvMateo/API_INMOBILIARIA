namespace Inmobiliaria_API.DTOs
{
    public class TypesOperacionesDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public bool? Active { get; set; }
    }
    public class createTypesOperacionesDTO
    {
        public string? Name { get; set; }
        public bool? Active { get; set; } = true;
    }
    public class updateTypesOperacionesDTO
    {
        public string? Name { get; set; }
        public bool? Active { get; set; }
    }
    public class deleteTypesOperacionesDTO
    {
        public int Id { get; set; }
    }
}
