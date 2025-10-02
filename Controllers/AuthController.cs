using System;
using System.Threading.Tasks;
using Inmobiliaria_API.Data;
using Inmobiliaria_API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inmobiliaria_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;

        public AuthController(ApplicationDbContext db)
        {
            _db = db;
        }

        public class LoginResponse
        {
            public string Email { get; set; } = string.Empty;
            public string Rol { get; set; } = string.Empty;
            public string Token { get; set; } = string.Empty;
            public DateTime ExpiresAt { get; set; }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthDTO req)
        {
            if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Email y password son requeridos");

            var user = await _db.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == req.Email && u.Activo);

            if (user == null)
                return Unauthorized("Usuario o contraseña inválidos");

            // ⚠️ Comparación en texto plano
            if (!string.Equals(user.PasswordHash, req.Password))
                return Unauthorized("Usuario o contraseña inválidos");

            var token = Guid.NewGuid().ToString("N");

            var resp = new LoginResponse
            {
                Email = user.Email,
                Rol = user.Rol,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(8)
            };

            return Ok(resp);
        }

        [HttpPost("seed-admin")]
        public async Task<IActionResult> SeedAdmin()
        {
            var email = "admin@demo.com";
            var exists = await _db.Usuarios.AnyAsync(u => u.Email == email);
            if (exists) return Ok("Ya existe un admin");

            _db.Usuarios.Add(new Models.usuarios
            {
                Nombre = "Admin",
                Email = email,
                PasswordHash = "admin123", // ⚠️ Texto plano
                Rol = "admin",
                Activo = true
            });

            await _db.SaveChangesAsync();

            return Ok("Admin creado");
        }
    }
}
