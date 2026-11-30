namespace Csag.Extensions.DataSeeding.Tests.Core.UnitTests.Fakes.RecordingSeeds
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;

    /// <summary>
    /// Records each run of a recording seed.
    /// </summary>
    /// <remarks>
    /// The seeder creates the seeds itself, so a test cannot get the seed instances of a run.
    /// Thus the log is static. A test that reads it is in the <see cref="SeederStateCollection"/> and clears the log first.
    /// </remarks>
    public static class SeedRunLog
    {
        /// <summary>
        /// The recorded runs, in the order in which the seeds ran.
        /// </summary>
        private static readonly ConcurrentQueue<SeedRun> Runs = new();

        /// <summary>
        /// Gets or sets the action that a recording seed calls after it records its run.
        /// </summary>
        public static Action<Type>? OnRun { get; set; }

        /// <summary>
        /// Gets the recorded runs, in the order in which the seeds ran.
        /// </summary>
        public static IReadOnlyList<SeedRun> Entries => Runs.ToList();

        /// <summary>
        /// Removes the recorded runs and the <see cref="OnRun"/> action.
        /// </summary>
        public static void Clear()
        {
            Runs.Clear();
            OnRun = null;
        }

        /// <summary>
        /// Records the run of a seed, then calls the <see cref="OnRun"/> action.
        /// </summary>
        /// <param name="seedType">The type of the seed that runs.</param>
        /// <param name="scopedServiceId">The ID of the scoped service that the seed received.</param>
        /// <param name="cancellationToken">The token that the seed received.</param>
        public static void Record(Type seedType, string scopedServiceId, CancellationToken cancellationToken)
        {
            Runs.Enqueue(new SeedRun(seedType, scopedServiceId, cancellationToken));
            OnRun?.Invoke(seedType);
        }
    }
}
