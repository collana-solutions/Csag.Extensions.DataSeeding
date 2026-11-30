namespace Csag.Extensions.DataSeeding.Tests.Core.UnitTests
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Csag.Extensions.DataSeeding.Tests.Common.Fakes.Services;
    using Csag.Extensions.DataSeeding.Tests.Core.UnitTests.Fakes.RecordingSeeds;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Shouldly;
    using Xunit;
    using Xunit.Abstractions;

    /// <summary>
    /// Tests how the seeder runs the seeds: cancellation and failure.
    /// </summary>
    [Collection(SeederStateCollection.Name)]
    public sealed class SeederRunTests : IDisposable
    {
        /// <summary>
        /// The test output helper.
        /// </summary>
        private readonly ITestOutputHelper testOutputHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SeederRunTests"/> class.
        /// </summary>
        /// <param name="testOutputHelper">The test output helper.</param>
        public SeederRunTests(ITestOutputHelper testOutputHelper)
        {
            this.testOutputHelper = testOutputHelper;
            SeedRunLog.Clear();
        }

        /// <inheritdoc />
        public void Dispose()
        {
            SeedRunLog.Clear();
        }

        /// <summary>
        /// Tests that each seed receives the token that the caller gave to <see cref="ISeeder.SeedAsync"/>.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task EachSeedReceivesTheTokenOfTheCaller()
        {
            // Arrange
            var seeder = this.CreateSeeder();
            using var cancellationTokenSource = new CancellationTokenSource();

            // Act
            await seeder.SeedAsync(cancellationTokenSource.Token);

            // Assert
            SeedRunLog.Entries.Count.ShouldBe(2);
            SeedRunLog.Entries.ShouldAllBe(run => run.CancellationToken == cancellationTokenSource.Token);
        }

        /// <summary>
        /// Tests that a token that is cancelled while a seed runs stops the run before the next seed.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task TokenCancelledDuringASeedStopsTheRunBeforeTheNextSeed()
        {
            // Arrange
            var seeder = this.CreateSeeder();
            using var cancellationTokenSource = new CancellationTokenSource();
            SeedRunLog.OnRun = seedType =>
            {
                if (seedType == typeof(FirstRecordingSeed))
                {
                    cancellationTokenSource.Cancel();
                }
            };

            // Act & Assert
            await Should.ThrowAsync<OperationCanceledException>(() => seeder.SeedAsync(cancellationTokenSource.Token));
            SeedRunLog.Entries.Select(run => run.SeedType).ShouldBe(new[] { typeof(FirstRecordingSeed) });
        }

        /// <summary>
        /// Tests that a token that is already cancelled runs no seed.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task AlreadyCancelledTokenRunsNoSeed()
        {
            // Arrange
            var seeder = this.CreateSeeder();
            using var cancellationTokenSource = new CancellationTokenSource();
            await cancellationTokenSource.CancelAsync();

            // Act & Assert
            await Should.ThrowAsync<OperationCanceledException>(() => seeder.SeedAsync(cancellationTokenSource.Token));
            SeedRunLog.Entries.ShouldBeEmpty();
        }

        /// <summary>
        /// Tests that a token that is already cancelled stops the run also when no seed is registered.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task AlreadyCancelledTokenThrowsAlsoWithoutSeeds()
        {
            // Arrange: the assembly of typeof(object) contains no seed
            var services = new ServiceCollection();
            services.AddLogging(builder => builder.AddXUnit(this.testOutputHelper));
            services.AddDataSeeding(typeof(object).Assembly);
            var seeder = services.BuildServiceProvider().GetRequiredService<ISeeder>();
            using var cancellationTokenSource = new CancellationTokenSource();
            await cancellationTokenSource.CancelAsync();

            // Act & Assert
            await Should.ThrowAsync<OperationCanceledException>(() => seeder.SeedAsync(cancellationTokenSource.Token));
        }

        /// <summary>
        /// Tests that a seed that throws stops the run, that the exception reaches the caller, and that the seeds after it do not run.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task FailingSeedStopsTheRunAndTheExceptionReachesTheCaller()
        {
            // Arrange
            var seeder = this.CreateSeeder();
            var seedException = new InvalidOperationException("The seed failed.");
            SeedRunLog.OnRun = seedType =>
            {
                if (seedType == typeof(FirstRecordingSeed))
                {
                    throw seedException;
                }
            };

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(() => seeder.SeedAsync(CancellationToken.None));

            // Assert
            exception.ShouldBeSameAs(seedException);
            SeedRunLog.Entries.Select(run => run.SeedType).ShouldBe(new[] { typeof(FirstRecordingSeed) });
        }

        /// <summary>
        /// Creates a seeder for the seeds of this assembly.
        /// </summary>
        /// <returns>The <see cref="ISeeder"/>.</returns>
        private ISeeder CreateSeeder()
        {
            var services = new ServiceCollection();
            services.AddLogging(builder => builder.AddXUnit(this.testOutputHelper));
            services.AddSingleton<IFakeSingletonService, FakeSingletonService>();
            services.AddScoped<IFakeScopedService, FakeScopedService>();
            services.AddTransient<IFakeTransientService, FakeTransientService>();
            services.AddScoped<IFakeScopedServiceWithDependency, FakeScopedServiceWithDependency>();
            services.AddDataSeeding(typeof(SeederRunTests).Assembly);

            return services.BuildServiceProvider().GetRequiredService<ISeeder>();
        }
    }
}
