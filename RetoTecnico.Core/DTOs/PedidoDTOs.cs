using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetoTecnico.Core.DTOs
{
    public class PedidoDTOs
    {
    }
    public class CreatePedidoDto
    {
        public string NumeroPedido { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }
    public class UpdatePedidoDto
    {
        public string Cliente { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
