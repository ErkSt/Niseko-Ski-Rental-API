using Niseko.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Domain.Interfaces
{
    public interface IReservationRepository  
    {
        Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    }
}
