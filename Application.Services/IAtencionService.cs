using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTOs;

namespace Application.Services
{
    public interface IAtencionService
    {
        Task<TurnoDTO> AddAsync(CrearTurnoDTO dto);
        Task ConfirmarAsync(int idAtencion);

        Task CancelarAsync(int idAtencion);
    }
}
