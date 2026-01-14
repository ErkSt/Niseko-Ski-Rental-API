using Niseko.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Domain.Interfaces
{
    public interface IEquipmentRepository
    {
        Task<Equipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<Equipment>> GetAvailableAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default);

        // No ponemos "Save" o "Update" aquí si usamos UnitOfWork, 
        // pero para simplicidad inicial podemos agregar métodos de escritura.
        Task AddAsync(Equipment equipment, CancellationToken cancellationToken = default);
    }
}
