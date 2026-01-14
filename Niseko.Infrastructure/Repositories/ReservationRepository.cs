using Microsoft.EntityFrameworkCore;
using Niseko.Domain.Entities;
using Niseko.Domain.Interfaces;
using Niseko.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Infrastructure.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        public readonly ApplicationDbContext _context;

        public ReservationRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
        {
            await _context.Reservations.AddAsync(reservation, cancellationToken);
        }
        public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Reservations.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<List<Reservation>> GetAllByCustomerId(Guid idCustomer, CancellationToken cancellationToken = default)
        {
            return await _context.Reservations.Where( r => r.CustomerId.Equals(idCustomer)).ToListAsync(cancellationToken);
        }
    }
}
