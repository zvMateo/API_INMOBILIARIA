namespace Inmobiliaria_API.Models
{
    public class usuarios
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Rol { get; set; } = "user";
        public bool Activo { get; set; } = true;
    }
}
