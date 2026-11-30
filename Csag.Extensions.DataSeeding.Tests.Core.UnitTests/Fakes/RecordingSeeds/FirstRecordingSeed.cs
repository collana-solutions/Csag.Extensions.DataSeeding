namespace Csag.Extensions.DataSeeding.Tests.Core.UnitTests.Fakes.RecordingSeeds
{
    using System.Threading;
    using System.Threading.Tasks;
    using Csag.Extensions.DataSeeding.Tests.Common.Fakes.Services;

    /// <summary>
    /// A seed that writes its run to the <see cref="SeedRunLog"/>.
    /// </summary>
    public class FirstRecordingSeed : ISeed
    {
        /// <summary>
        /// The scoped service.
        /// </summary>
        private readonly IFakeScopedService scopedService;

        /// <summary>
        /// Initializes a new instance of the <see cref="FirstRecordingSeed"/> class.
        /// </summary>
        /// <param name="scopedService">The scoped service.</param>
        public FirstRecordingSeed(IFakeScopedService scopedService)
        {
            this.scopedService = scopedService;
        }

        /// <inheritdoc />
        public Task SeedAsync(CancellationToken cancellationToken)
        {
            SeedRunLog.Record(this.GetType(), this.scopedService.ServiceId, cancellationToken);
            return Task.CompletedTask;
        }
    }
}
