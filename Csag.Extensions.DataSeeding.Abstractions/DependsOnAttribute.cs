namespace Csag.Extensions.DataSeeding
{
    using System;
    using System.Linq;

    /// <summary>
    /// Specifies the seeds that this seed depends on for execution order.
    /// The seeder first runs the registered seeds of this list. Then it runs this seed.
    /// </summary>
    /// <example>
    /// <code>
    /// [DependsOn(typeof(UsersSeed), typeof(RolesSeed))]
    /// public class UserPermissionsSeed : ISeed
    /// {
    ///     public async Task SeedAsync(CancellationToken cancellationToken)
    ///     {
    ///         // This will run after UsersSeed and RolesSeed complete
    ///     }
    /// }
    /// </code>
    /// </example>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class DependsOnAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DependsOnAttribute"/> class.
        /// </summary>
        /// <param name="seedTypes">The types of seeds that this seed depends on. All types must implement <see cref="ISeed"/>.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="seedTypes"/> is null.</exception>
        /// <remarks>
        /// The attribute keeps each type one time, also when you give it more than one time.
        /// </remarks>
        /// <exception cref="ArgumentException">Thrown when a seed type is null or does not implement <see cref="ISeed"/>.</exception>
        public DependsOnAttribute(params Type[] seedTypes)
        {
            if (seedTypes == null)
            {
                throw new ArgumentNullException(nameof(seedTypes));
            }

            // Validate all types implement ISeed
            foreach (var seedType in seedTypes)
            {
                if (seedType == null)
                {
                    throw new ArgumentException("Seed type cannot be null.", nameof(seedTypes));
                }

                if (!typeof(ISeed).IsAssignableFrom(seedType))
                {
                    throw new ArgumentException($"Type '{seedType.FullName}' must implement ISeed interface.", nameof(seedTypes));
                }
            }

            this.SeedTypes = seedTypes.Distinct().ToArray();
        }

        /// <summary>
        /// Gets the types of seeds that this seed depends on.
        /// </summary>
        /// <value>An array of seed types that must implement <see cref="ISeed"/>.</value>
        public Type[] SeedTypes { get; }
    }
}
