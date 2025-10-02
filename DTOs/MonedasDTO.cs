namespace Inmobiliaria_API.DTOs
{
    public class MonedasDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Symbol { get; set; }
        public bool? Active { get; set; }
    }

    public class MonedasCreateDTO
    {
        public string? Name { get; set; }
        public string? Symbol { get; set; }
        public bool? Active { get; set; }
    }

    public class MonedasUpdateDTO
    {
        public string? Name { get; set; }
        public string? Symbol { get; set; }
        public bool? Active { get; set; }
    }

    public class MonedasDeleteDTO
    {
        public int Id { get; set; }
    }
}
