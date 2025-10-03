using Application.Behaviors;
using Domain.Abstractions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddApplication(this IServiceCollection services) {
            
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetAssembly(typeof(Application.AssemblyReference))!));
            var applicationAssembly = typeof(Application.AssemblyReference).Assembly;
            var seederTypes = applicationAssembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract)
                .Where(t => typeof(IDataSeeder).IsAssignableFrom(t));
            services.AddValidatorsFromAssembly(applicationAssembly, includeInternalTypes: true);
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            foreach (var seederType in seederTypes)
            {
                // Register the concrete seeder type as a Transient service
                services.AddScoped(seederType);
            }
            return services;
        }

    }
}
