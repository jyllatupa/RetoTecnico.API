using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RetoTecnico.API.Helper;
using RetoTecnico.Core.DTOs;
using RetoTecnico.Core.Entities;
using RetoTecnico.Core.Interfaces;

namespace RetoTecnico.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthController(IUserRepository userRepository, IJwtTokenService jwtTokenService)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
        }

        /// Inicia sesión y obtiene un token JWT.
        /// <param name="loginDto">Credenciales del usuario.</param>
        /// <returns>Token JWT y tiempo de expiración.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _userRepository.GetByEmailAsync(loginDto.Email);

            var passwordEncriptado = PasswordHash.obtenermd5(loginDto.Password);

            if (user == null || user.Password != passwordEncriptado) 
            {
                return Unauthorized("Credenciales inválidas.");
            }

            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Token = token,
                ExpiresIn = 7200 // 2 horas
            });
        }

        /// Registra un nuevo usuario (Para propósitos de prueba).
        /// <param name="loginDto">Datos del usuario.</param>
        /// <returns>Usuario creado.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] LoginDto loginDto)
        {
            if (await _userRepository.GetByEmailAsync(loginDto.Email) != null)
            {
                return BadRequest("El usuario ya existe.");
            }

            var user = new User
            {
                Email = loginDto.Email,
                Password = PasswordHash.obtenermd5(loginDto.Password),
                Role = "User"
            };

            await _userRepository.AddAsync(user);

            return Ok(new { Message = "Usuario registrado exitosamente." });
        }
    }
}
