using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Application.Features.Commands.CreateReservation
{
    public class CreateReservationCommandValidator:AbstractValidator<CreateReservationCommand>
    {
        public CreateReservationCommandValidator()
        {
            RuleFor(x => x.EquipmentId)
            .NotEmpty().WithMessage("El ID del equipo es requerido.");

            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("El ID del cliente es requerido.");

            RuleFor(x => x.StartDate)
                .GreaterThan(DateTime.UtcNow.Date).WithMessage("La fecha de inicio debe ser futura.");

            RuleFor(x => x.EndDate)
                .GreaterThan(x => x.StartDate).WithMessage("La fecha de fin debe ser posterior al inicio.");
        }

    }
}
