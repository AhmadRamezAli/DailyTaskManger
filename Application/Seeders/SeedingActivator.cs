using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Seeders
{
    using System;
    using System.Linq;
    using System.Reflection;
    using System.Collections.Generic;
    using Domain.Abstractions;
    using MediatR;
    using Microsoft.Extensions.DependencyInjection;

    public class SeedingActivator
    {
        public static async Task ActivateAndExecuteSeeders(IServiceProvider serviceProvider, Assembly assemblyToScan)
        {
            if (assemblyToScan == null)
            {
                throw new ArgumentNullException(nameof(assemblyToScan), "The assembly to scan cannot be null.");
            }

            Console.WriteLine($"--- Starting Scoped Seeding Activation in Assembly: {assemblyToScan.GetName().Name} ---");

            // 1. Create a service scope
            // This is CRITICAL for database operations (like DbContext) to ensure they are properly scoped

            using (var scope = serviceProvider.CreateScope())
            {
                var scopedServiceProvider = scope.ServiceProvider;

                // 2. Use Reflection to find all relevant types
                var seederTypes = assemblyToScan.GetTypes()
                    .Where(t => t.IsClass && !t.IsAbstract)
                    .Where(t => typeof(IDataSeeder).IsAssignableFrom(t))
                    .ToList();

                if (!seederTypes.Any())
                {
                    Console.WriteLine("No ISeeder implementations found.");
                    return;
                }

                Console.WriteLine($"Found {seederTypes.Count} seeder implementations.");

                // 3. Loop over the types, resolve the instance from DI, and execute
                foreach (var seederType in seederTypes)
                {
                    try
                    {
                        Console.WriteLine($"Activating and executing seeder: {seederType.Name}...");

                        // Dynamic Resolution: Use the service provider to get an instance
                        // This allows the seeder's constructor to use Dependency Injection.
                        var seederInstance = (IDataSeeder)scopedServiceProvider.GetRequiredService(seederType);

                        // Execute the seeding logic
                        await seederInstance.Execute();

                        Console.WriteLine($"Successfully executed seeder: {seederType.Name}.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error executing seeder {seederType.Name}: {ex.Message}");
                        // Consider logging the full exception details
                    }
                }
            }

            Console.WriteLine("--- Scoped Seeding Activation Complete ---");
        }
    }
}

