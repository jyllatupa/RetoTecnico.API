using RetoTecnico.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetoTecnico.Core.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}
