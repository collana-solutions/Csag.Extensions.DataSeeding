namespace Csag.Extensions.DataSeeding
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// The Seeding singleton.
    /// </summary>
    internal sealed class Seeding
    {
        /// <summary>
        /// The lazy singleton instantiation.
        /// </summary>
        private static readonly Lazy<Seeding> Lazy = new(() => new Seeding());

        /// <summary>
        /// The assemblies that contain the seeds.
        /// </summary>
        private IReadOnlyList<Assembly> seedsAssemblies = Array.Empty<Assembly>();

        /// <summary>
        /// The service provider.
        /// </summary>
        private IServiceProvider? serviceProvider;

        /// <summary>
        /// Prevents a default instance of the <see cref="Seeding"/> class from being created.
        /// </summary>
        private Seeding()
        {
        }

        /// <summary>
        /// Gets the instance.
        /// </summary>
        internal static Seeding Instance => Lazy.Value;

        /// <summary>
        /// Gets the seeds.
        /// </summary>
        internal IReadOnlyList<ISeed> Seeds { get; private set; } = Enumerable.Empty<ISeed>().ToList();

        /// <summary>
        /// Stores the assemblies that <see cref="ServiceCollectionExtensions.AddDataSeeding"/> scanned for seeds.
        /// </summary>
        /// <param name="assemblies">The assemblies containing the <see cref="ISeed"/> implementations.</param>
        internal void Configure(IReadOnlyList<Assembly> assemblies)
        {
            this.seedsAssemblies = assemblies;
        }

        /// <summary>
        /// Stores the service provider for the next runs and loads the registered seeds from it.
        /// </summary>
        /// <remarks>
        /// This instance is shared by the whole process. Thus the last call sets the seeds and the service provider for every seeder.
        /// </remarks>
        /// <param name="serviceProvider">The service provider.</param>
        internal void UseServiceProvider(IServiceProvider serviceProvider)
        {
            if (this.seedsAssemblies.Count == 0)
            {
                throw new InvalidOperationException("Cannot find the assemblies containing the seeds. Did you call the Configure() method before calling this?");
            }

            // Store the service provider for creating scopes during execution
            this.serviceProvider = serviceProvider;

            var logger = serviceProvider.GetRequiredService<ILogger<Seeding>>();

            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.LogTrace("Scan configured assemblies for seeds");
                foreach (var seedsAssembly in this.seedsAssemblies)
                {
                    logger.LogTrace("Assembly full name: '{SeedsAssemblyFullName}'", seedsAssembly.FullName);
                }
            }

            using (var seedResolveScope = serviceProvider.CreateScope())
            {
                var seeds = seedResolveScope.ServiceProvider.GetServices<ISeed>().ToList();

                // Check for duplicate seed types immediately after collection
                var seedTypes = seeds.Select(seed => seed.GetType()).ToList();
                var duplicateTypes = seedTypes.GroupBy(type => type)
                    .Where(group => group.Count() > 1)
                    .Select(group => group.Key)
                    .ToList();

                if (duplicateTypes.Any())
                {
                    var duplicateTypeNames = string.Join(", ", duplicateTypes.Select(type => type.FullName));
                    var message = $"Duplicate seed type(s) detected: {duplicateTypeNames}.\n" +
                                  "This usually means the same seed class was registered more than once.\n" +
                                  "Possible causes:\n" +
                                  "- Multiple calls to AddDataSeeding() for the same assembly\n" +
                                  "- Overlapping assembly scans\n" +
                                  "- Manual registration of seeds in addition to automatic scanning\n" +
                                  "\nPlease review your dependency injection setup to ensure each seed type is only registered once.";

                    throw new InvalidOperationException(message);
                }

                this.Seeds = seeds;
            }

            logger.LogDebug("{SeedsCount} seeds have been found and loaded", this.Seeds.Count);
            logger.LogTrace("{SeedCount} seed implementations found", this.Seeds.Count);
            logger.LogDebug("Seeding instance ready");
        }

        /// <summary>
        /// Creates a new service scope for seed execution.
        /// </summary>
        /// <returns>A new service scope.</returns>
        internal IServiceScope CreateScope()
        {
            if (this.serviceProvider is null)
            {
                throw new InvalidOperationException("Service provider not configured. Call UseServiceProvider first.");
            }

            return this.serviceProvider.CreateScope();
        }
    }
}
