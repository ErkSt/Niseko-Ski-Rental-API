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
    public class EquipmentRepository : IEquipmentRepository
    {
        private readonly ApplicationDbContext _context;
        public EquipmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }   

        public async Task<Equipment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Equipments.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task AddAsync (Equipment equipment, CancellationToken cancellationToken = default)
        {
            await _context.Equipments.AddAsync(equipment, cancellationToken);
        }

        // Aquí demostramos un filtro básico usando EF Core
        public async Task<List<Equipment>> GetAvailableAsync(DateTime start, DateTime end, CancellationToken cancellationToken = default)
        {
            // Lógica simplificada: Buscar equipos que NO tengan reservas que se solapen con estas fechas
            // (Esto lo refinaremos luego, por ahora es estructura)
            return await _context.Equipments
                .Where(e => !_context.Reservations.Any(r =>
                    r.EquipmentId == e.Id &&
                    r.StartDate < end &&
                    r.EndDate > start)) // Lógica de solapamiento de fechas
                .ToListAsync(cancellationToken);
        }
    }
}
