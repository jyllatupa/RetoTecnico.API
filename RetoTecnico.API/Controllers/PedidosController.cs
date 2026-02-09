using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetoTecnico.Core.DTOs;
using RetoTecnico.Core.Entities;
using RetoTecnico.Core.Interfaces;

namespace RetoTecnico.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Protege todos los endpoints de este controlador
    public class PedidosController : ControllerBase
    {
        private readonly IPedidoRepository _pedidoRepository;

        public PedidosController(IPedidoRepository pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        /// Obtiene todos los pedidos.
        /// <returns>Lista de pedidos.</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        {
            var pedidos = await _pedidoRepository.GetAllAsync();
            return Ok(pedidos);
        }

        /// Obtiene un pedido por su ID.
        /// <param name="id">ID del pedido.</param>
        /// <returns>Detalles del pedido.</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);

            if (pedido == null)
            {
                return NotFound();
            }

            return Ok(pedido);
        }

        /// Crea un nuevo pedido.
        /// <param name="createPedidoDto">Datos del pedido.</param>
        /// <returns>Pedido creado.</returns>
        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(CreatePedidoDto createPedidoDto)
        {
            if (createPedidoDto.Total <= 0)
            {
                return BadRequest("El total del pedido debe ser mayor a 0.");
            }

            if (await _pedidoRepository.ExistsAsync(createPedidoDto.NumeroPedido))
            {
                return BadRequest("El número de pedido ya existe.");
            }

            var pedido = new Pedido
            {
                NumeroPedido = createPedidoDto.NumeroPedido,
                Cliente = createPedidoDto.Cliente,
                Fecha = DateTime.Now,
                Total = createPedidoDto.Total,
                Estado = "Registrado"
            };

            await _pedidoRepository.AddAsync(pedido);

            return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedido);
        }

        /// Actualiza un pedido existente.
        /// <param name="id">ID del pedido a actualizar.</param>
        /// <param name="updatePedidoDto">Nuevos datos del pedido.</param>
        /// <returns>Resultado de la operación.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPedido(int id, UpdatePedidoDto updatePedidoDto)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);

            if (pedido == null)
            {
                return NotFound();
            }

            if (updatePedidoDto.Total <= 0)
            {
                return BadRequest("El total del pedido debe ser mayor a 0.");
            }

            pedido.Cliente = updatePedidoDto.Cliente;
            pedido.Total = updatePedidoDto.Total;
            pedido.Estado = updatePedidoDto.Estado;

            await _pedidoRepository.UpdateAsync(pedido);

            return NoContent();
        }

        /// Elimina un pedido por su ID.
        /// <param name="id">ID del pedido a eliminar.</param>
        /// <returns>Resultado de la operación.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePedido(int id)
        {
            var pedido = await _pedidoRepository.GetByIdAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }

            await _pedidoRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
