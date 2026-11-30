namespace Csag.Extensions.DataSeeding.Tests.Core.UnitTests.Fakes.RecordingSeeds
{
    using System;
    using System.Threading;

    /// <summary>
    /// One run of a recording seed.
    /// </summary>
    /// <param name="SeedType">The type of the seed that ran.</param>
    /// <param name="ScopedServiceId">The ID of the scoped service that the seed received.</param>
    /// <param name="CancellationToken">The token that the seed received.</param>
    public sealed record SeedRun(Type SeedType, string ScopedServiceId, CancellationToken CancellationToken);
}
