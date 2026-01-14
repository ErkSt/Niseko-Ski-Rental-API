using Niseko.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Domain.Entities
{
    public class Reservation
    {
        public Guid Id { get; private set; }
        public Guid EquipmentId { get; private set; }
        public Guid CustomerId { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }
        public DateTime CreatedOnUtc { get; private set; }

        // Propiedad calculada
        public int TotalDays => (EndDate - StartDate).Days;

        private Reservation() { }

        public Reservation(Guid equipmentId, Guid customerId, DateTime start, DateTime end)
        {
            if (start < DateTime.UtcNow.Date)
            {
                // Domain Exception (La definiremos abajo)
                throw new DomainException("No se puede reservar en el pasado.");
            }

            if (end <= start)
            {
                throw new DomainException("La fecha de fin debe ser posterior al inicio.");
            }

            Id = Guid.NewGuid();
            EquipmentId = equipmentId;
            CustomerId = customerId;
            StartDate = start;
            EndDate = end;
            CreatedOnUtc = DateTime.UtcNow;
        }
    }
}
