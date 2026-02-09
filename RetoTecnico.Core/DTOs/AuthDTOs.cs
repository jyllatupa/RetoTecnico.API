using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetoTecnico.Core.DTOs
{
    public class AuthDTOs
    {
    }

    /// Objeto de Transferencia de Datos (DTO) para la solicitud de inicio de sesión.
    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    /// DTO para la respuesta de autenticación exitosa.
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
    }
}
