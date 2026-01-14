using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Niseko.Application.Behaviours;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Niseko.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;

            // Registrar MediatR y decirle que busque Handlers en este Assembly
            services.AddMediatR(configuration =>
            {
                configuration.RegisterServicesFromAssembly(assembly);

                // Registrar el Pipeline de Validación
                configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            // Registrar todos los validadores de FluentValidation automáticamente
            services.AddValidatorsFromAssembly(assembly);

            return services;
        }
    }
}
