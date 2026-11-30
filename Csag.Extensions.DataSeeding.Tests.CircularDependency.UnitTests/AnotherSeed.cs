namespace Csag.Extensions.DataSeeding.Tests.CircularDependency.UnitTests
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Another seed with no dependencies
    /// </summary>
    /// <remarks>
    /// The seeder creates the seeds itself, so a test cannot get the seed instances of a run.
    /// Thus the seed counts its runs in a static field, and a test resets the count before it runs the seeder.
    /// </remarks>
    public class AnotherSeed : ISeed
    {
        /// <summary>
        /// The number of runs since the last reset.
        /// </summary>
        private static int runCount;

        /// <summary>
        /// Gets the number of runs since the last reset.
        /// </summary>
        public static int RunCount => Volatile.Read(ref runCount);

        /// <summary>
        /// Sets the number of runs to zero.
        /// </summary>
        public static void ResetRunCount()
        {
            Volatile.Write(ref runCount, 0);
        }

        /// <inheritdoc />
        public Task SeedAsync(CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref runCount);
            return Task.CompletedTask;
        }
    }
}
