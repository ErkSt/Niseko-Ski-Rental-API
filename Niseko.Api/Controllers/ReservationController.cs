using MediatR;
using Microsoft.AspNetCore.Mvc;
using Niseko.Application.Features.Commands.CreateReservation;

namespace Niseko.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReservationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateReservationCommand command)
        {
            // El controller no sabe NADA de lógica. Solo pasa la bola.
            var reservationId = await _mediator.Send(command);

            // Devolvemos 201 Created
            return CreatedAtAction(nameof(Create), new { id = reservationId }, reservationId);
        }
    }
}
