using MediatR;
using Niseko.Domain.Entities;
using Niseko.Domain.Exceptions;
using Niseko.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Application.Features.Commands.CreateReservation
{
    public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, Guid>
    {
        private readonly IEquipmentRepository _equipmentRepository;
        private readonly IReservationRepository _reservationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateReservationCommandHandler(IEquipmentRepository equipmentRepository, IReservationRepository reservationRepository, IUnitOfWork unitOfWork)
        {
            _equipmentRepository = equipmentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
        {
            // 1. Validar reglas de negocio que requieren base de datos
            // (Ej: Verificar si el equipo existe y si está disponible en esas fechas)

            var equipment = await _equipmentRepository.GetByIdAsync(request.EquipmentId, cancellationToken);
            if (equipment == null)
            {
                throw new DomainException($"El equipo con ID {request.EquipmentId} no existe.");
            }

            // Esta lógica de "disponible" la definimos en la interfaz del repo en la fase 1.
            // Ojo: GetAvailableAsync devolvía una lista. Aquí podríamos necesitar un método 
            // específico "IsAvailableAsync" o reutilizar la lógica filtrando en memoria si la lista es pequeña, 
            // pero lo ideal es consultar a la DB.
            // Para este ejemplo, asumiremos que validamos disponibilidad:
            var availableEquipment = await _equipmentRepository.GetAvailableAsync(request.StartDate, request.EndDate, cancellationToken);

            if (!availableEquipment.Any(e => e.Id == request.EquipmentId))
            {
                throw new DomainException($"El equipo no está disponible para las fechas seleccionadas.");
            }

            // 2. Crear la entidad de Dominio
            var reservation = new Reservation(
                request.EquipmentId,
                request.CustomerId,
                request.StartDate,
                request.EndDate
            );

            // 3. Persistir (Aquí es donde EF Core hace su magia en la capa de Infra, nosotros ni nos enteramos)
            await _reservationRepository.AddAsync(reservation); 
            await _unitOfWork.SaveChangesAsync(cancellationToken); 

            return reservation.Id;
        }
    }
}
