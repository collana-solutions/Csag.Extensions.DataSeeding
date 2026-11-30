namespace Csag.Extensions.DataSeeding.Tests.MultiDependency.UnitTests
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Records the order in which the seeds of this assembly run.
    /// </summary>
    /// <remarks>
    /// The seeder creates the seeds itself, so a test cannot get the seed instances of a run.
    /// Thus the log is static, and a test clears it before it runs the seeder.
    /// </remarks>
    public static class RunOrder
    {
        /// <summary>
        /// The types of the seeds that ran, in the order of their runs.
        /// </summary>
        private static readonly ConcurrentQueue<Type> Runs = new();

        /// <summary>
        /// Gets the types of the seeds that ran, in the order of their runs.
        /// </summary>
        public static IReadOnlyList<Type> SeedTypes => Runs.ToList();

        /// <summary>
        /// Removes the recorded runs.
        /// </summary>
        public static void Clear()
        {
            Runs.Clear();
        }

        /// <summary>
        /// Records the run of a seed.
        /// </summary>
        /// <param name="seedType">The type of the seed that runs.</param>
        public static void Record(Type seedType)
        {
            Runs.Enqueue(seedType);
        }
    }
}
