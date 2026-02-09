using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RetoTecnico.Core.Entities;
using RetoTecnico.Core.Interfaces;
using RetoTecnico.Infrastructure.Data;

namespace RetoTecnico.Infrastructure.Repositories
{
    /// Implementación del repositorio de Pedidos utilizando Entity Framework Core.
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ApplicationDbContext _context;

        public PedidoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pedido>> GetAllAsync()
        {
            // Retorna todos los pedidos ordenados por fecha descendente
            return await _context.Pedidos.OrderByDescending(p => p.Fecha).ToListAsync();
        }

        public async Task<Pedido?> GetByIdAsync(int id)
        {
            return await _context.Pedidos.FindAsync(id);
        }

        public async Task<Pedido> AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }

        public async Task UpdateAsync(Pedido pedido)
        {
            _context.Entry(pedido).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido != null)
            {
                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(string numeroPedido)
        {
            return await _context.Pedidos.AnyAsync(p => p.NumeroPedido == numeroPedido);
        }
    }
}
