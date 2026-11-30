namespace Csag.Extensions.DataSeeding.Tests.MultiDependency.UnitTests
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Foundation seed A for multi-dependency testing.
    /// </summary>
    public class FoundationSeedA : ISeed
    {
        /// <inheritdoc />
        public Task SeedAsync(CancellationToken cancellationToken)
        {
            RunOrder.Record(this.GetType());
            return Task.CompletedTask;
        }
    }
}
