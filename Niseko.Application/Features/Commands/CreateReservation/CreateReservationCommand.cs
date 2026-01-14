using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Application.Features.Commands.CreateReservation
{
    public record CreateReservationCommand(Guid EquipmentId, Guid CustomerId, DateTime StartDate, DateTime EndDate) : IRequest<Guid>
    {
    }
}
