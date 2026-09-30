using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Model;

namespace Data
{
    public interface IAtencionRepository
    {
        Task AddAsync(Atencion atencion);
        Task<Atencion?> GetAsync(int idAtencion);

        Task UpdateAsync(Atencion atencion);
        Task<bool> ExisteTurnoAsync(int idMedico, DateTime fechaAtencion, string horaAtencion);
        Task<int> ObtenerProximoNroIngresoAsync();
    }
}
